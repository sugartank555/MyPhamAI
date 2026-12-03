from zipfile import ZipFile
from lxml import etree
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','m':'http://schemas.openxmlformats.org/officeDocument/2006/math'}
with ZipFile(r'C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=etree.fromstring(z.read('word/document.xml'))
 p=root.findall('.//w:body/w:p',ns)
 for i in [1004,1009,1013,1017,1021,1022]:
  print(i,'accents',p[i].xpath('.//m:accPr/m:chr/@m:val',namespaces=ns),'bars',len(p[i].xpath('.//m:bar',namespaces=ns)),'text',''.join(p[i].xpath('.//w:t/text()|.//m:t/text()',namespaces=ns)))
  for a in p[i].xpath('.//m:acc',namespaces=ns): print('accent',etree.tostring(a,encoding='unicode').split('</m:accPr>')[-1][-700:])
