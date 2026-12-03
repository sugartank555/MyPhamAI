from pathlib import Path
from pypdf import PdfReader
import re
p=Path('C:/Users/admin/Downloads/DoAntotnghiepm_bo_sung_tai_lieu_tham_khao.pdf');doc=PdfReader(p);out=Path('.review/pdf-final');out.mkdir(exist_ok=True)
ss=[(p.extract_text() or '').encode('utf-8','replace').decode('utf-8') for p in doc.pages]
(out/'text.txt').write_text('\n\n'.join('PDF PAGE '+str(i+1)+'\n'+s for i,s in enumerate(ss)),encoding='utf-8')
print('PAGES',len(doc.pages))
for i,s in enumerate(ss):
 if any(k in s for k in ['Chương 1:','Chương 2:','Chương 3:','TÀI LIỆU THAM KHẢO','Hình 2.3.','Hình 2.5.','Hình 2.14.','3.5. Đánh giá','MAE','[25]','IOTS']):print('MATCH',i+1,re.sub(r'\s+',' ',s)[:1000])
print('LOW CONTENT',[(i+1,len(s.strip())) for i,s in enumerate(ss) if len(s.strip())<140])
print('REFERENCES END\n'+'\n'.join(ss[-5:]))

