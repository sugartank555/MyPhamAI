from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math'}
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 r=E.fromstring(z.read('word/document.xml'));ps=r.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=n)
 ss=[''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n)) for p in ps]
 Path('.review/dec2.txt').write_text('\n'.join(str(i)+' | '+s for i,s in enumerate(ss)),encoding='utf-8')
 for term in ['2.1.4. Quy trình nghiệp vụ','2.3.9 Thiết kế','2.3.10 Phương pháp','Chương 3: CÀI ĐẶT','3.5. Đánh giá']:
  starts=[i for i,s in enumerate(ss) if s.startswith(term)]
  if starts:
   start=starts[-1]; count=70 if term.startswith('2.1') else 45 if term.startswith('2.3') else 90 if term.startswith('Chương') else 14
   print('\nSECTION',term); print('\n'.join(str(i)+' | '+ss[i] for i in range(start,min(start+count,len(ss)))))
