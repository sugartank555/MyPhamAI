from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
p=Path('output/DoAntotnghiepm_bo_sung_tai_lieu_tham_khao.docx');n={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main'}
with ZipFile(p) as z:parts={i.filename:(i,z.read(i.filename)) for i in z.infolist()}
r=E.fromstring(parts['word/document.xml'][1]);count=0
for para in r.xpath('//w:body/w:p',namespaces=n):
 ts=para.xpath('.//w:t',namespaces=n);full=''.join(t.text or '' for t in ts)
 if 'IOTS' not in full:continue
 start=full.index('IOTS');end=start+4;pos=0
 for t in ts:
  s=t.text or '';lo=pos;hi=pos+len(s);pos=hi
  if hi<=start or lo>=end:continue
  before=s[:max(0,start-lo)];after=s[max(0,end-lo):]
  t.text=before+('IoT' if lo<=start<hi else '')+after
 count+=1
parts['word/document.xml']=(parts['word/document.xml'][0],E.tostring(r,xml_declaration=True,encoding='UTF-8',standalone=True))
with ZipFile(p,'w') as z:
 for info,data in parts.values():z.writestr(info,data)
print('cover fixes',count)
