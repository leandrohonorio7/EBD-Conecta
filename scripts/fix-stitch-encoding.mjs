import fs from "node:fs";
import path from "node:path";

const root = path.resolve("docs/stitch-html");

const replacements = [
  ["â€”", "—"],
  ["â€¢", "•"],
  ["⬢", "•"],
  ["Ã¡", "á"],
  ["Ã ", "à"],
  ["Ã£", "ã"],
  ["Ã¢", "â"],
  ["Ã©", "é"],
  ["Ãª", "ê"],
  ["Ã­", "í"],
  ["Ã³", "ó"],
  ["Ã´", "ô"],
  ["Ãº", "ú"],
  ["Ã§", "ç"],
  ["Ã€", "À"],
  ["Ã‰", "É"],
  ["Ã“", "Ó"],
  ["Ã‡", "Ç"],
  ["Âº", "º"],
  ["Âª", "ª"],
  ["âœ“", "✓"]
];

function walk(directory) {
  for (const entry of fs.readdirSync(directory, { withFileTypes: true })) {
    const filePath = path.join(directory, entry.name);

    if (entry.isDirectory()) {
      walk(filePath);
    } else if (entry.isFile() && filePath.endsWith(".html")) {
      let content = fs.readFileSync(filePath, "utf8");

      for (const [incorrect, correct] of replacements) {
        content = content.split(incorrect).join(correct);
      }

      fs.writeFileSync(filePath, content, "utf8");
    }
  }
}

walk(root);
