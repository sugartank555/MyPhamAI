from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math','a':'http://schemas.openxmlformats.org/drawingml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=E.fromstring(z.read('word/document.xml'));ps=root.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=n)
 rels={e.get('Id'):e.get('Target') for e in E.fromstring(z.read('word/_rels/document.xml.rels'))}
 for i,p in enumerate(ps):
  s=''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n))
  if 'sai số tuyệt đối trung bình' in s:
   for j in range(i,i+5):
    q=ps[j];print('MATH',j,''.join(q.xpath('.//w:t/text()|.//m:t/text()',namespaces=n)))
    print('DRAWING',q.xpath('.//a:blip/@r:embed',namespaces=n))
    print('OLE',E.tostring(q,encoding='unicode')[:1500])
    for k,rid in enumerate(q.xpath('.//a:blip/@r:embed',namespaces=n)):
     t=rels[rid];dest=Path('.review')/('math-new-'+str(j)+Path(t).suffix);dest.write_bytes(z.read('word/'+t));print('IMAGE',dest)
  if i>1100 and p.xpath('.//a:blip/@r:embed',namespaces=n):
   print('FIGURE',i, ''.join(ps[min(i+1,len(ps)-1)].xpath('.//w:t/text()',namespaces=n)))
   for rid in p.xpath('.//a:blip/@r:embed',namespaces=n):
    t=rels[rid];dest=Path('.review')/('current-figure-'+str(i)+Path(t).suffix);dest.write_bytes(z.read('word/'+t));print('IMAGE',dest)
