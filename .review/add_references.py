from zipfile import ZipFile, ZIP_DEFLATED
from lxml import etree as E
from pathlib import Path
from copy import deepcopy
import re, json, hashlib
src=Path('C:/Users/admin/Pictures/DoAntotnghiepm.docx')
out=Path('C:/Users/admin/source/repos/MyPhamAI/output');out.mkdir(exist_ok=True)
dest=out/'DoAntotnghiepm_bo_sung_tai_lieu_tham_khao.docx'
W='http://schemas.openxmlformats.org/wordprocessingml/2006/main';R='http://schemas.openxmlformats.org/officeDocument/2006/relationships';P='http://schemas.openxmlformats.org/package/2006/relationships';M='http://schemas.openxmlformats.org/officeDocument/2006/math'
n={'w':W,'m':M}
def tag(s):return '{'+W+'}'+s
def txt(p):return ''.join(p.xpath('.//w:t/text()|.//m:t/text()',namespaces=n))
with ZipFile(src) as z:
 root=E.fromstring(z.read('word/document.xml'));body=root.find(tag('body'));children=list(body)
 ref=max(i for i,p in enumerate(children) if txt(p)=='TÀI LIỆU THAM KHẢO')
 template=next(p for p in children[ref+1:] if txt(p).startswith('[1]'))
 ppr=deepcopy(template.find(tag('pPr')));rpr=deepcopy(template.find('w:r/w:rPr',n))
 rels=E.fromstring(z.read('word/_rels/document.xml.rels'))
 # Retain the numbering and all existing sources, joining entries that had been split across paragraphs.
 entries=[]
 for p in children[ref+1:]:
  if p.tag!=tag('p'):continue
  s=txt(p).strip()
  if not s:continue
  if re.match(r'^\[\s*\d+\s*\]',s):entries.append(s)
  elif entries:entries[-1]+=' '+s
 assert len(entries)==17
 entries=[re.sub(r'\s+',' ',s).replace('(n.d.)','(Không ghi năm)') for s in entries]
 entries[11]='[12] Hyndman, R. J., & Athanasopoulos, G. (2021). Forecasting: Principles and Practice (3rd ed.). OTexts. Chương 3: Time series decomposition, phần Moving averages. Truy cập tại: https://otexts.com/fpp3/decomposition.html'
 entries[6]='[7] Microsoft. (Không ghi năm). Introduction to authorization in ASP.NET Core. Microsoft Learn. Truy cập tại: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-8.0'
 new=[
 ('L’Oréal','Không ghi năm','L’Oréal Paris Beauty Genius','https://www.loreal.com/en/articles/science-and-technology/loreal-paris-beauty-genius/'),
 ('KiotViet','Không ghi năm','Phần mềm quản lý cửa hàng mỹ phẩm','https://www.kiotviet.vn/phan-mem-quan-ly-ban-hang-my-pham'),
 ('Sapo','Không ghi năm','Phần mềm quản lý cửa hàng mỹ phẩm chuyên biệt','https://www.sapo.vn/phan-mem-quan-ly-cua-hang-my-pham.html'),
 ('Lewis, P., và cộng sự','2020','Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks. arXiv:2005.11401','https://arxiv.org/abs/2005.11401'),
 ('Espressif Systems','Không ghi năm','ESP HTTP Client — ESP32-S3. ESP-IDF Programming Guide','https://docs.espressif.com/projects/esp-idf/en/stable/esp32s3/api-reference/protocols/esp_http_client.html'),
 ('payOS','Không ghi năm','Tài liệu tích hợp payOS','https://payos.vn/docs/'),
 ('NIST','Không ghi năm','IoT. Computer Security Resource Center Glossary','https://csrc.nist.gov/glossary/term/iot'),
 ('GS1','2024','How do GS1 GTINs™ and barcodes work? GS1 GO Customer Service Portal','https://support.gs1.org/support/solutions/articles/43000734095-how-do-gs1-gtins-and-barcodes-work-')]
 entries += [f'[{j}] {a}. ({yr}). {title}. Truy cập ngày 03/12/2026 tại: {url}' for j,(a,yr,title,url) in enumerate(new,18)]
 # Replace only the bibliography paragraphs, preserving all prior content and section properties.
 for p in children[ref+1:]:
  if p.tag==tag('p'):body.remove(p)
 def run(parent,s):
  rr=E.SubElement(parent,tag('r'));rr.append(deepcopy(rpr));t=E.SubElement(rr,tag('t'));t.set('{http://www.w3.org/XML/1998/namespace}space','preserve');t.text=s
 for s in entries:
  p=E.Element(tag('p'));p.append(deepcopy(ppr))
  # Reference entries flow naturally, but keep each entry on a single page.
  keep=E.SubElement(p.find(tag('pPr')),tag('keepLines'))
  jc=p.find('w:pPr/w:jc',n)
  if jc is not None:jc.set(tag('val'),'left')
  m=re.search(r'https?://\S+',s)
  if m:
   run(p,s[:m.start()]);rid='rIdReviewRef'+str(len(rels)+1)
   E.SubElement(rels,'{'+P+'}Relationship',Id=rid,Type=R+'/hyperlink',Target=m.group(0),TargetMode='External')
   link=E.SubElement(p,tag('hyperlink'));link.set('{'+R+'}id',rid);run(link,m.group(0))
   if m.end()<len(s):run(p,s[m.end():])
  else:run(p,s)
  sect=body.find(tag('sectPr'))
  if sect is not None:sect.addprevious(p)
  else:body.append(p)
 # Small verified editorial corrections from the review.
 cover=0
 for t in root.xpath('//w:t',namespaces=n):
  if t.text and 'IOTS' in t.text:t.text=t.text.replace('IOTS','IoT');cover+=1
 for p in root.xpath('//w:body/w:p',namespaces=n):
  s=txt(p)
  if s.startswith('3.3.4 '):
   nodes=p.xpath('.//w:t',namespaces=n)
   for t in nodes:
    if t.text and '3.3.4' in t.text:t.text=t.text.replace('3.3.4','3.3.4.',1);break
  if 'là lượng xuất thực tế' in s and 'số trường hợp đánh giá' in s:
   # Native equation index of the actual quantity: i -> j.
   for t in p.xpath('.//m:sSub/m:sub//m:t',namespaces=n):
    if t.text=='i':t.text='j'
 # Add attribution to the comparison table without inventing a source for original figures.
 caption=next(p for p in body.findall(tag('p')) if txt(p).startswith('Bảng 1.1.'))
 source_p=E.Element(tag('p'));source_p.append(deepcopy(ppr));run(source_p,'Nguồn: Tác giả tổng hợp từ tài liệu của L’Oréal, KiotViet và Sapo [18]–[20].');caption.addnext(source_p)
 settings=E.fromstring(z.read('word/settings.xml'));uf=settings.find(tag('updateFields'))
 if uf is None:uf=E.SubElement(settings,tag('updateFields'))
 uf.set(tag('val'),'true')
 changed={'word/document.xml':E.tostring(root,xml_declaration=True,encoding='UTF-8',standalone=True),'word/_rels/document.xml.rels':E.tostring(rels,xml_declaration=True,encoding='UTF-8',standalone=True),'word/settings.xml':E.tostring(settings,xml_declaration=True,encoding='UTF-8',standalone=True)}
 with ZipFile(dest,'w',ZIP_DEFLATED) as outz:
  for info in z.infolist():outz.writestr(info,changed.get(info.filename,z.read(info.filename)))
 # Verify media and every unrelated package part were preserved.
 with ZipFile(dest) as zz, ZipFile(src) as zcheck:
  assert zz.testzip() is None
  assert all(zcheck.read(k)==zz.read(k) for k in zcheck.namelist() if k not in changed)
  newroot=E.fromstring(zz.read('word/document.xml'))
  texts=[txt(p) for p in newroot.findall('.//w:body/w:p',n)]
  ri=texts.index('TÀI LIỆU THAM KHẢO');nums=[int(re.match(r'^\[(\d+)\]',s).group(1)) for s in texts[ri+1:] if re.match(r'^\[(\d+)\]',s)]
  assert nums==list(range(1,26))
  cited=set(map(int,re.findall(r'\[(\d+)\]',' '.join(texts[:ri]))));assert cited.issubset(set(nums))
 print(json.dumps({'output':str(dest),'references':len(entries),'body_citations_resolved':sorted(cited),'cover_fixes':cover,'media_and_unrelated_parts_preserved':True},ensure_ascii=False))

