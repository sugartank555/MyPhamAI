from zipfile import ZipFile
from lxml import etree
from pathlib import Path
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math','a':'http://schemas.openxmlformats.org/drawingml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
with ZipFile(r'C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=etree.fromstring(z.read('word/document.xml')); styles=etree.fromstring(z.read('word/styles.xml')); ps=root.findall('.//w:body/w:p',ns)
 for sid in ['2','3','4']:
  s=styles.find(f'w:style[@w:styleId="{sid}"]',ns)
  print('STYLE',sid,etree.tostring(s,encoding='unicode')[-3500:] if s is not None else None)
 for i,p in enumerate(ps):
  st=p.find('w:pPr/w:pStyle',ns)
  text=''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=ns))
  if st is not None and st.get('{'+ns['w']+'}val')=='3':
   print('H2',i,text,'DIRECT',etree.tostring(p.find('w:pPr',ns),encoding='unicode').split('>')[-12:],'before empty',sum(1 for q in ps[max(0,i-3):i] if not q.xpath('.//w:t|.//w:drawing',namespaces=ns)))
  if 1022<=i<=1047: print('SECTION',i,text,'acc',p.xpath('.//m:accPr/m:chr/@m:val',namespaces=ns),'bars',len(p.xpath('.//m:bar',namespaces=ns)))
  if 1098<=i<=1120: print('TEST',i,text)
 rels={x.get('Id'):x.get('Target') for x in etree.fromstring(z.read('word/_rels/document.xml.rels'))}
 # Extract the last image in the testing section for inspection.
 for i in range(1098,min(1125,len(ps))):
  for rid in ps[i].xpath('.//a:blip/@r:embed',namespaces=ns):
   name='word/'+rels[rid]; dest=Path('tmp/review-20261129/latest-evidence'+Path(name).suffix);dest.write_bytes(z.read(name));print('IMAGE',i,dest)
