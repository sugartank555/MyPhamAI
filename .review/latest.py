from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math'}
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 r=E.fromstring(z.read('word/document.xml'));ps=r.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=n)
 ss=[''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n)) for p in ps]
 Path('.review/latest.txt').write_text('\n'.join(str(i)+' | '+s for i,s in enumerate(ss)),encoding='utf-8')
 start=max(i for i,s in enumerate(ss) if s.startswith('3.3 ' ) or s.startswith('3.3. '))
 end=next(i for i in range(start+1,len(ss)) if ss[i].startswith('3.4.'))
 print('SECTION 3.3\n'+'\n'.join(str(i)+' | '+ss[i] for i in range(start,end)))
 for term in ['3.5. Đánh giá','2.3.9 Thiết kế','2.3.10 Phương pháp']:
  st=max(i for i,s in enumerate(ss) if s.startswith(term));en=min(st+(14 if term.startswith('3') else 28),len(ss));print('\n'+'\n'.join(str(i)+' | '+ss[i] for i in range(st,en)))
 print('\nREMAINING FLAGS')
 for i,s in enumerate(ss):
  if any(t in s for t in ['IOTS','IOTs','tương tự hình mẫu','cần đối chiếu với mã nguồn','Trongđó','[Dán','Hình 3.6.','Bảng 3.3.']): print(i,s[:1000])
