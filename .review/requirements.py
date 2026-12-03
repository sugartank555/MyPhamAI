from zipfile import ZipFile
from lxml import etree as E
import re
n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math','a':'http://schemas.openxmlformats.org/drawingml/2006/main','wp':'http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing'}
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 r=E.fromstring(z.read('word/document.xml'));ps=r.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=n);ss=[''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n)) for p in ps]
 for i,s in enumerate(ss):
  if i<355 and (s.startswith('Chương') or s.startswith('1.') or s.startswith('2.3.')):print('TOC',i,s)
 ch1=max(i for i,s in enumerate(ss) if s.startswith('Chương 1:'));ch2=max(i for i,s in enumerate(ss) if s.startswith('Chương 2:'));ch3=max(i for i,s in enumerate(ss) if s.startswith('Chương 3:'));ref=max(i for i,s in enumerate(ss) if s=='TÀI LIỆU THAM KHẢO')
 print('CH1 words',len(' '.join(ss[ch1:ch2]).split()))
 print('BODY CITATIONS',[(i,s[:250]) for i,s in enumerate(ss) if ch1<=i<ref and re.search(r'\[\s*\d+',s)])
 print('FOOTNOTE PARTS',[x for x in z.namelist() if 'footnotes' in x or 'endnotes' in x]);print('NOTE REFERENCES',len(r.xpath('//w:footnoteReference|//w:endnoteReference',namespaces=n)))
 print('SOURCES IN CH1');print('\n'.join(s for s in ss[ch1:ch2] if 'Nguồn:' in s))
 print('REFERENCES');print('\n'.join(ss[ref:]))
 print('SECTIONS')
 for s in r.xpath('//w:sectPr',namespaces=n):
  for tag in ['pgSz','pgMar']:print(tag,s.find('w:'+tag,n).attrib if s.find('w:'+tag,n) is not None else None)
 print('CH2 IMAGE SIZES cm')
 for i in range(ch2,ch3):
  for e in ps[i].xpath('.//wp:extent',namespaces=n):
   labels=[s for s in ss[i+1:i+5] if s.startswith('Hình')]
   print(i,round(int(e.get('cx'))/360000,2),round(int(e.get('cy'))/360000,2),labels[:1])
