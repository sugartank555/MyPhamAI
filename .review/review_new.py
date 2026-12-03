from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
import difflib
n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math','a':'http://schemas.openxmlformats.org/drawingml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=E.fromstring(z.read('word/document.xml'))
 ps=root.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=n)
 lines=[str(i)+' | '+''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n)) for i,p in enumerate(ps)]
 old=Path('.review/full.txt').read_text(encoding='utf-8').splitlines()
 Path('.review/new-full.txt').write_text('\n'.join(lines),encoding='utf-8')
 # Ignore changing block numbers when comparing content.
 a=[s.split(' | ',1)[-1] for s in old]; b=[s.split(' | ',1)[-1] for s in lines]
 print('\n'.join(difflib.unified_diff(a,b,fromfile='previous',tofile='current',n=2)))
 print('\n--- CURRENT TEST SECTION ---')
 start=next(i for i,s in enumerate(b) if s.startswith('3.4. Kiểm thử'))
 print('\n'.join(lines[start:start+25]))
 rels={e.get('Id'):e.get('Target') for e in E.fromstring(z.read('word/_rels/document.xml.rels'))}
 for i in range(start,min(start+25,len(ps))):
  for k,rid in enumerate(ps[i].xpath('.//a:blip/@r:embed',namespaces=n)):
   target=rels[rid]; p=Path('.review')/('new-test-'+str(i)+Path(target).suffix);p.write_bytes(z.read('word/'+target));print('IMAGE',p)
