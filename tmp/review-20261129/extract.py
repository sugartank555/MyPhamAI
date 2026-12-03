from zipfile import ZipFile
from lxml import etree
from pathlib import Path
import json
src=Path(r'C:/Users/admin/Pictures/DoAntotnghiep.docx')
out=Path('tmp/review-20261129')
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main'}
with ZipFile(src) as z:
 root=etree.fromstring(z.read('word/document.xml'))
 lines=[]
 for i,p in enumerate(root.findall('.//w:body/w:p',ns)):
  text=''.join(p.xpath('.//w:t/text()',namespaces=ns))
  style=p.find('w:pPr/w:pStyle',ns)
  if text: lines.append(f'P{i} [{style.get("{"+ns["w"]+"}val") if style is not None else ""}] {text}')
 for i,t in enumerate(root.findall('.//w:tbl',ns)):
  lines.append(f'\nTABLE {i}')
  for row in t.findall('w:tr',ns):
   lines.append(' | '.join(''.join(c.xpath('.//w:t/text()',namespaces=ns)) for c in row.findall('w:tc',ns)))
 (out/'content.txt').write_text('\n'.join(lines),encoding='utf-8')
 print('paragraphs',len(lines),'tables',len(root.findall('.//w:tbl',ns)),'images',len([n for n in z.namelist() if n.startswith('word/media/')]))
 for name in ['docProps/app.xml','word/comments.xml']:
  if name in z.namelist(): print(name,z.read(name).decode()[:5000])
