from zipfile import ZipFile
from lxml import etree as E
from pathlib import Path
from PIL import Image, ImageOps, ImageDraw
ns={'w':'http://schemas.openxmlformats.org/wordprocessingml/2006/main','a':'http://schemas.openxmlformats.org/drawingml/2006/main','r':'http://schemas.openxmlformats.org/officeDocument/2006/relationships'}
out=Path('.review')
with ZipFile('C:/Users/admin/Pictures/DoAntotnghiep.docx') as z:
 root=E.fromstring(z.read('word/document.xml'))
 rels={x.get('Id'):x.get('Target') for x in E.fromstring(z.read('word/_rels/document.xml.rels'))}
 ps=root.xpath('//w:body/w:p|//w:body/w:tbl',namespaces=ns)
 tiles=[]
 for i,p in enumerate(ps):
  if i not in [684,732,900,952,1136,1145]: continue
  for k,rid in enumerate(p.xpath('.//a:blip/@r:embed',namespaces=ns)):
   target=rels[rid]; data=z.read('word/'+target)
   fp=out/(str(i)+'-'+str(k)+Path(target).suffix);fp.write_bytes(data)
   im=Image.open(fp).convert('RGB'); print(i,fp,im.size)
   thumb=ImageOps.contain(im,(950,670)); tile=Image.new('RGB',(1000,720),'#dddddd');tile.paste(thumb,((1000-thumb.width)//2,35));ImageDraw.Draw(tile).text((10,10),str(i),fill='black');tiles.append(tile)
 sheet=Image.new('RGB',(2000,720*((len(tiles)+1)//2)),'white')
 for i,t in enumerate(tiles):sheet.paste(t,((i%2)*1000,(i//2)*720))
 sheet.save(out/'figures.jpg')
