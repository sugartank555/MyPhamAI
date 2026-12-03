from pathlib import Path
from PIL import Image,ImageDraw
out=Path('.review/pdf-final');fs=sorted(out.glob('page-*.jpg'));print('pages rendered',len(fs))
for start in range(0,len(fs),12):
 sheet=Image.new('RGB',(1800,2900),'#ddd');d=ImageDraw.Draw(sheet)
 for k in range(start,min(start+12,len(fs))):
  im=Image.open(fs[k]);im.thumbnail((580,690));x=(k-start)%3*600;y=(k-start)//3*725;sheet.paste(im,(x+10,y+25));d.text((x+12,y+5),str(k+1),fill='black')
 sheet.save(out/f'overview-{start+1:03d}.jpg')
