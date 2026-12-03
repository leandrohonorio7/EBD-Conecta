import Dexie, { type Table } from 'dexie'
import { apiRequest } from './auth'

export type OfflineAttendanceItem = {
  studentId: string
  present: boolean
  broughtBible: boolean
  broughtMagazine: boolean
  isVisitor: boolean
  isOnTime: boolean
  offeringAmount: number | null
  clientOperationId: string
}

export type OfflineAttendanceBatch = {
  id?: number
  batchId: string
  classId: string
  lessonId: string
  items: OfflineAttendanceItem[]
  createdAt: string
  synced: boolean
}

class EbdOfflineDatabase extends Dexie {
  attendanceBatches!: Table<OfflineAttendanceBatch, number>

  constructor() {
    super('EBDConectaOffline')
    this.version(1).stores({
      attendanceBatches: '++id,batchId,createdAt,synced'
    })
  }
}

export const offlineDb = new EbdOfflineDatabase()

export async function queueAttendance(batch: OfflineAttendanceBatch) {
  await offlineDb.attendanceBatches.put({ ...batch, synced: false })
}

export async function syncPendingAttendance() {
  const batches = await offlineDb.attendanceBatches.where('synced').equals(0).toArray()

  for (const batch of batches) {
    await apiRequest('/api/v1/attendance/sync', {
      method: 'POST',
      headers: { 'X-Offline-Sync-Batch-Id': batch.batchId },
      body: JSON.stringify({
        classId: batch.classId,
        lessonId: batch.lessonId,
        items: batch.items
      })
    })

    await offlineDb.attendanceBatches.update(batch.id!, { synced: true })
  }

  return batches.length
}
