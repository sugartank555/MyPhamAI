from zipfile import ZipFile
from lxml import etree
from pathlib import Path
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','a':'http://schemas.openxmlformats.org/drawingml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
with ZipFile(r'C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=etree.fromstring(z.read('word/document.xml'))
 rels={x.get('Id'):x.get('Target') for x in etree.fromstring(z.read('word/_rels/document.xml.rels'))}
 pars=root.findall('.//w:body/w:p',ns)
 for idx in [603,650,783,795,807,818,827,831,835,991]:
  p=pars[idx]
  ids=p.xpath('.//a:blip/@r:embed',namespaces=ns)
  for j,rid in enumerate(ids):
   name='word/'+rels[rid]
   dest=Path(f'tmp/review-20261129/p{idx}-{j}'+Path(name).suffix)
   dest.write_bytes(z.read(name))
   print(idx,str(dest))
 print('FIELDS',root.xpath('.//w:instrText/text()',namespaces=ns)[:25])
 print('HYPERLINKS',[(k,v) for k,v in rels.items() if v.startswith('http')])
