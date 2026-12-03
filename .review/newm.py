from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
import re
n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math','wp':'http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing'}
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiepm.docx') as z:
 r=E.fromstring(z.read('word/document.xml'));ps=r.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=n);ss=[''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n)) for p in ps]
 Path('.review/newm.txt').write_text('\n'.join(str(i)+' | '+s for i,s in enumerate(ss)),encoding='utf-8')
 ch1=max(i for i,s in enumerate(ss) if s.startswith('Chương 1:'));ch2=max(i for i,s in enumerate(ss) if s.startswith('Chương 2:'));ref=max(i for i,s in enumerate(ss) if s=='TÀI LIỆU THAM KHẢO')
 print('CH1 WORDS',len(' '.join(ss[ch1:ch2]).split()))
 print('TOC\n'+'\n'.join(s for s in ss[:ch1] if s.startswith(('Chương','1.','3.3','3.5','TÀI LIỆU'))))
 print('CITATIONS', sorted(set(re.findall(r'\[(\d+)\]',' '.join(ss[ch1:ref]))),key=int))
 print('CH1\n'+'\n'.join(str(i)+' | '+ss[i] for i in range(ch1,ch2)))
 print('REFERENCES\n'+'\n'.join(str(i)+' | '+ss[i] for i in range(ref,len(ss))))
 print('FLAGS')
 for i,s in enumerate(ss):
  if any(t in s for t in ['IOTS','Trongđó','tương tự hình mẫu','cần đối chiếu với mã nguồn','[Dán','Hình 3.6.','Bảng 3.3.']):print(i,s[:200])
