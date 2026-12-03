---
name: "EBD Viva — Design System"
description: "Mobile-first PWA design system for EBD Viva, a warm, modern Brazilian Portuguese Sunday Bible School and daily devotional app."
---

## Overview

EBD Viva is a mobile-first Progressive Web App designed for Brazilian church communities—connecting students, parents, and Sunday School teachers in a warm, welcoming, and effortless one-handed experience. The visual style blends **Modern Material clarity** with **warm community hospitality**: crisp off-white canvases (`#F8F9FA`), tactile white cards with generous 16px rounded corners, and a grounded indigo-blue primary (`#3B5BDB`) that evokes trust and reflection. Gamification (streaks, XP, class rankings) uses vibrant amber-gold (`#F59F00`), attendance and quiz mastery use fresh green (`#2F9E44`), pastoral care alerts use soft orange (`#F76707`), and WhatsApp community invites use recognizable WhatsApp green (`#25D366`).

## Colors

The palette is strictly light-mode first, optimized for bright Sunday morning church environments and comfortable daily reading. Every semantic hue is paired with an accessible foreground token and a soft tinted container for badges, alerts, and feedback panels.

- **Primary (Indigo Blue `#3B5BDB`):** Main actions, active navigation, lesson hero gradients, and primary CTAs.
- **Gold / Amber (`#F59F00`):** Dual-streak badges, XP counters, quiz rewards, and reward shop highlights.
- **Success (`#2F9E44`):** Attendance toggles, completed journey steps, and correct quiz answers.
- **Pastoral (`#F76707`):** Pastoral care alerts ("Sentimos sua falta") and absence tags.
- **WhatsApp (`#25D366`):** Visual invite cards and direct pastoral/friend outreach buttons.

```yaml
colors:
  primary: "#3B5BDB"
  on-primary: "#FFFFFF"
  primary-container: "#EDF2FF"
  on-primary-container: "#1E3A8A"
  primary-dark: "#2B4ACB"
  on-primary-dark: "#FFFFFF"
  secondary: "#4C6EF5"
  on-secondary: "#0C0C0C"
  gold: "#F59F00"
  on-gold: "#1A1400"
  gold-container: "#FFF9DB"
  on-gold-container: "#7A4F00"
  success: "#2F9E44"
  on-success: "#07260D"
  success-container: "#EBFBEE"
  on-success-container: "#1B6E2D"
  pastoral: "#F76707"
  on-pastoral: "#1F0B00"
  pastoral-container: "#FFF4E6"
  on-pastoral-container: "#9C3B00"
  whatsapp: "#25D366"
  on-whatsapp: "#052B13"
  whatsapp-container: "#E7FCEB"
  on-whatsapp-container: "#0E6B30"
  error: "#E03131"
  on-error: "#FFFFFF"
  error-container: "#FFF5F5"
  on-error-container: "#9B1C1C"
  background: "#F8F9FA"
  on-background: "#1A1B23"
  surface: "#FFFFFF"
  surface-container-low: "#F1F3F5"
  surface-container: "#E9ECEF"
  surface-container-high: "#DEE2E6"
  on-surface: "#1A1B23"
  on-surface-variant: "#495057"
  outline: "#868E96"
  outline-variant: "#DEE2E6"
```

## Typography

**Plus Jakarta Sans** leads headlines, lesson titles, and gamification numbers with friendly geometric warmth. **Inter** handles all body copy, scripture passages, and UI labels for crisp legibility on small mobile screens. **JetBrains Mono** is reserved for church join codes (e.g. `EBD-4829`).

```yaml
typography:
  display-lg:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 36px
    fontWeight: 800
    lineHeight: 42px
    letterSpacing: -0.5px
  display-lg-mobile:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 28px
    fontWeight: 800
    lineHeight: 34px
    letterSpacing: -0.4px
  headline-lg:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 24px
    fontWeight: 700
    lineHeight: 30px
    letterSpacing: -0.3px
  headline-md:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 20px
    fontWeight: 700
    lineHeight: 26px
    letterSpacing: -0.2px
  title-lg:
    fontFamily: "Plus Jakarta Sans"
    fontSize: 17px
    fontWeight: 700
    lineHeight: 24px
    letterSpacing: -0.1px
  title-md:
    fontFamily: "Inter"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 22px
    letterSpacing: 0px
  body-lg:
    fontFamily: "Inter"
    fontSize: 16px
    fontWeight: 400
    lineHeight: 25px
    letterSpacing: 0px
  body-md:
    fontFamily: "Inter"
    fontSize: 14px
    fontWeight: 400
    lineHeight: 21px
    letterSpacing: 0px
  label-lg:
    fontFamily: "Inter"
    fontSize: 14px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0px
  label-md:
    fontFamily: "Inter"
    fontSize: 12px
    fontWeight: 600
    lineHeight: 16px
    letterSpacing: 0.2px
  label-sm:
    fontFamily: "Inter"
    fontSize: 11px
    fontWeight: 600
    lineHeight: 14px
    letterSpacing: 0.3px
  mono-md:
    fontFamily: "JetBrains Mono"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 20px
    letterSpacing: 0.5px
```

## Layout & Spacing

Designed for one-handed mobile use (`390px` viewport width, fluid single-column grid with `16px` horizontal page padding and `16px` vertical section gaps). Touch targets are at least `44px` tall, with primary actions spanning full card width (`w-full`) and bottom navigation anchored cleanly above safe-area padding (`pb-24` on scrollable `<main>`).

```yaml
spacing:
  gutter-xs: 4px
  gutter-sm: 8px
  gutter-md: 12px
  gutter-lg: 16px
  gutter-xl: 24px
  section: 24px
  page-margin: 16px
```

## Elevation & Depth

Cards sit on the `#F8F9FA` off-white canvas as crisp `#FFFFFF` surfaces with subtle ambient shadows (`0 2px 10px rgba(26, 27, 35, 0.05)`) and hairline `1px` `outline-variant` borders where needed for separation. Fixed bottom navigation bars and sticky headers use solid `#FFFFFF` surfaces with a soft top/bottom border rather than heavy drop shadows.

## Shapes

Generous, approachable rounded corners define the tactile feel of EBD Viva: `16px` (`rounded-lg`) for all content cards and hero panels, `12px` (`rounded-md`) for buttons, inputs, and nested inner containers, and `9999px` (`rounded-full`) for avatars, XP pills, streak badges, and circular attendance toggles.

```yaml
rounded:
  sm: 8px
  DEFAULT: 12px
  md: 12px
  lg: 16px
  xl: 20px
  full: 9999px
```

## Motion & Micro-interaction

Interactions feel immediate and encouraging. Button presses and attendance toggles respond within `120ms`, tab transitions and modal drawers enter smoothly over `220ms` with a decelerating curve, and nothing loops distractingly.

```yaml
motion:
  state-change:
    duration: 120ms
    delay: 0ms
    timingFunction: ease-out
  surface-enter:
    duration: 220ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  surface-exit:
    duration: 150ms
    delay: 0ms
    timingFunction: cubic-bezier(0.3, 0, 1, 1)
```

## Voice & Content Strategy

All copy is written in warm, natural **Portuguese (Brazil)**, avoiding stiff religious jargon or corporate buzzwords. Headings use sentence case, action buttons use clear verb phrases ("Entrar na minha Igreja", "Fazer Check-in na Sala", "Gerar Convite Visual"), and gamification/pastoral messages encourage without guilt ("Sentimos sua falta", "Resposta correta! +30 XP").

## Components

Component implementations live as individual HTML sticker sheet files in
`components/`. Each file contains the canonical, styled HTML components with
`<!-- COMPONENT: name -->` comment markers. Read each file before use.

- **Badge** → `@components/badge.html` — `badge-numeric`, `badge-dot`
- **Button** → `@components/button.html` — `button-primary`, `button-icon`, `button-with-icon`
- **Card** → `@components/card.html` — `card-elevated`, `card-action`, `card-interactive`, `card-interactive-2`
- **Input Field** → `@components/input-field.html` — `input-field-text`, `input-field-icon`
- **Tabs** → `@components/tabs.html` — `tabs-horizontal`, `tabs-with-icon`
