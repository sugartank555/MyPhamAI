from zipfile import ZipFile
from lxml import etree
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math'}
with ZipFile(r'C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=etree.fromstring(z.read('word/document.xml'))
 pars=root.findall('.//w:body/w:p',ns)
 for i in range(997,1015):
  p=pars[i]
  print('P',i,etree.tostring(p,encoding='unicode')[:16000] if p.xpath('.//m:oMath',namespaces=ns) else ''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=ns)))
 print('ALL MATH COUNT',len(root.xpath('.//m:oMath',namespaces=ns)))
 print('MATH OR FORMULA TEXT')
 for i,p in enumerate(pars):
  s=''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=ns))
  if p.xpath('.//m:oMath',namespaces=ns) or any(x in s for x in ['Q_','MAE','0,6','trọng số 0','TÀI LIỆU THAM KHẢO','[1]','[2]','Hình 3.5','2025']): print(i,s)
 for t in root.findall('.//w:tbl',ns):
  s=''.join(t.xpath('.//w:t/text()',namespaces=ns))
  if 'Giá bán thay đổi' in s: print('ORDER TABLE',s)
