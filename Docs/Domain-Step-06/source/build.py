from docx import Document
from docx.shared import Pt,Cm,RGBColor
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from pathlib import Path
from collections import defaultdict
from zipfile import ZipFile
from lxml import etree
import re,sys
D=Path(__file__).parent
out=D.parent
qa=out.parent/'qa'
def tag(parent,k,**attrs):
    x=OxmlElement('w:'+k)
    for a,v in attrs.items():x.set(qn('w:'+a),str(v))
    parent.append(x)
    return x
def run(p,s,sz,col,b=False):
    for part in re.split(r'([A-Za-z][A-Za-z0-9._/\\-]*(?: [A-Za-z0-9._/\\-]+)*)',s):
        if not part:continue
        r=p.add_run(part)
        r.font.name='Tahoma';r.font.size=Pt(sz);r.font.color.rgb=RGBColor.from_string(col);r.bold=b
        pr=r._element.get_or_add_rPr()
        pr.rFonts.set(qn('w:cs'),'Tahoma')
        tag(pr,'szCs',val=int(sz*2))
        if b:tag(pr,'bCs')
        if re.search('[آ-ی]',part):tag(pr,'rtl')
        tag(pr,'lang',bidi='fa-IR')
def fmt(p,sp=7,lh=20,rtl=True):
    pp=p._p.get_or_add_pPr()
    if rtl:tag(pp,'bidi')
    p.paragraph_format.space_after=Pt(sp);p.paragraph_format.space_before=Pt(0)
    p.paragraph_format.line_spacing=Pt(lh)
    p.paragraph_format.keep_together=True
    p.alignment=2 if rtl else 0
    return p
def base(label):
    d=Document(); sec=d.sections[0]
    sec.page_width=Cm(21);sec.page_height=Cm(29.7);sec.left_margin=Cm(1.95);sec.right_margin=Cm(1.95)
    sec.top_margin=Cm(2.05);sec.bottom_margin=Cm(2);sec.header_distance=Cm(.9);sec.footer_distance=Cm(.85)
    title=d.styles['Title']._element.get_or_add_pPr()
    for border in title.findall(qn('w:pBdr')):title.remove(border)
    run(fmt(sec.header.paragraphs[0],0,15),'فناوری هوشمند لیزر سوما     /     '+label,9,'006C70',True)
    p=fmt(sec.footer.paragraphs[0],0,15)
    run(p,'پروژه SoumaPrinter      •      ۱۴۰۵/۱۰/۰۴       |       صفحه  ',9,'526779')
    tag(p._p,'fldSimple',instr='PAGE')
    d.core_properties.author='SoumaPrinter';d.core_properties.title=label
    return d
def table(d,rows):
    n=len(rows[0]); t=d.add_table(rows=0,cols=n)
    t.autofit=False
    tag(t._tbl.tblPr,'bidiVisual')
    widths={2:[5.05,12],3:[4.1,6.45,6.5],4:[5.65,4.2,2.1,5.1]}[n]
    for c,w in zip(t.columns,widths):c.width=Cm(w)
    margin=tag(t._tbl.tblPr,'tblCellMar')
    for k in ['top','bottom','left','right']:tag(margin,k,w=48 if k in ['top','bottom'] else 90,type='dxa')
    for i,vals in enumerate(rows):
        assert len(vals)==n,vals
        row=t.add_row();pr=row._tr.get_or_add_trPr();tag(pr,'cantSplit')
        if not i:tag(pr,'tblHeader')
        for j,(c,v) in enumerate(zip(row.cells,vals)):
            c.width=Cm(widths[j]);tag(c._tc.get_or_add_tcPr(),'shd',fill='145562' if not i else 'EAF3F5' if i%2 else 'F5F8FA')
            small=n==4 or len(rows)>16
            p=fmt(c.paragraphs[0],0,15 if small else 17,not bool(re.fullmatch('[a-zA-Z0-9_()., /-]+',v)))
            run(p,v,8.5 if small else 9.5,'FFFFFF' if not i else '193B4D',not i)
    fmt(d.add_paragraph(),0,6)
def page(d,lines,num,new):
    t=[]
    for i,x in enumerate(lines+['']):
        if x.startswith('|'):t.append(x[1:].split('|'));continue
        if t:table(d,t);t=[]
        if not x:continue
        if not i:
            p=fmt(d.add_paragraph(style='Heading 1' if num else 'Title'),12,32)
            p.paragraph_format.page_break_before=new
            run(p,x,17 if num else 18,'103947' if num else '000000',True)
        elif x.startswith('+'):
            p=fmt(d.add_paragraph(style='Heading 2'),5,23)
            p.paragraph_format.space_before=Pt(6)
            run(p,x[1:],13,'007574',True)
        elif x.startswith('@'):run(fmt(d.add_paragraph(),10,20),x[1:],10.5,'136C74',True)
        elif x.startswith('>'):run(fmt(d.add_paragraph(),4,16,False),x[1:],9,'214959')
        else:run(fmt(d.add_paragraph()),x,11,'20384D')
def make(name,label,content):
    sections=[s.strip().splitlines() for s in re.split(r'(?m)^#',content.strip()) if s.strip()]
    d=base(label)
    for i,lines in enumerate(sections):
        page(d,lines,i,i>0)
        if 'qa' in sys.argv and qa.exists():
            sample=base(label);page(sample,lines,i,False);sample.save(qa/(name+f'-{i+1:02}.docx'))
    file=out/(name+'.docx');d.save(file)
    with ZipFile(file) as z:
        assert not z.testzip()
        for a in z.namelist():
            if a.endswith('.xml'):etree.fromstring(z.read(a))
    doc=Document(file)
    print(name,len(sections),len(doc.tables),file.stat().st_size)
def read(n):return (D/n).read_text(encoding='utf-8-sig')
make('01-Proposal','پروپوزال فنی و اجرایی',read('proposal.txt'))

notes={"PrintOrders":"وزن سفارش در زمان ایجاد ذخیره می‌شود. وضعیت ۵ به معنی چاپ موفق است. خطای ثبت بانکی به‌تنهایی نباید سبب بازگرداندن آن به صف شود.","PrintOrderData":"این ستون‌ها محل محتوای حفاظت‌شدهٔ مجاز هستند. نوع باینری تضمین رمزنگاری نیست. نباید از فیلد پویا برای نگهداری دادهٔ کامل نوار یا کد امنیتی استفاده کرد.","PrintAttempts":"BootId در یک دوره تکرار می‌شود. شناسهٔ AttemptKey یک تلاش را مشخص می‌کند. پایان مهلت نشانهٔ قطعی چاپ نشدن نیست.","CardModels":"حالت ۰ پیش‌نمایش غیرفعال، ۱ نمایش بدون توقف و ۲ نیازمند تأیید پیش از ورود به صف است.","BankOutbox":"اگر پاسخ مبدأ مبهم باشد، ابتدا استعلام با مرجع قبلی لازم است. تلاش مجدد برای ثبت نتیجه نباید باعث صدور فرمان چاپ شود.","EzCadJobs":"هر رکورد یک نسخهٔ مستقل است. کنترل قالب رمز، هش و انطباق سفارش در دامنه انجام می‌شود. جزئیات قالب ذخیره‌سازی در بخش گام ششم این سند آمده است.","PrinterCommands":"فرمان باید با دوره اجرای سرویس، دستگاه و سازمان تطبیق داده شود. دریافت درخواست با اجرای واقعی یکسان نیست.","Priorities":"وزن بزرگ‌تر زودتر پردازش می‌شود. در تساوی، زمان ایجاد و سپس شناسه ملاک است.","CardTypes":"بانکی، هدیه و عضویت مثال‌اند. ثبت نوع کارت از نوع درخواست مستقل است.","RequestTypes":"ایجادی، المثنی، تمدید و تعویض مثال‌اند. صدور المثنی را با مجوز چاپ دوبارهٔ یک سفارش اشتباه نگیرید.","ReprintRequests":"اجرای هم‌زمان دو درخواست باید در آزمون تراکنشی جداگانه کنترل شود. آزمون فعلی مصرف یک‌باره را در شیء دامنه تأیید می‌کند.","Sessions":"قبل از پیاده‌سازی مدیریت نشست، نسبت این داده با AbpSessions تعیین شود تا مرجع ناهماهنگ ایجاد نشود."}
checks=[v[5:] for v in read('checks.txt').splitlines() if v.startswith('PASS ')]
tech=read('technical.txt')
for i in range(0,len(checks),20):
    tech+=f'\n#پیوست آزمون‌ها   {i+1} تا {min(i+20,len(checks))}\n@نتیجهٔ ثبت‌شده برای همهٔ موارد این صفحه موفق است. نام‌ها عین خروجی برنامهٔ آزمون‌اند.\n|ردیف|نام بررسی در پروژه Specs'
    for k,item in enumerate(checks[i:i+20],i+1):tech+=f'\n|{k}|{item}'
make('02-Engineering','گزارش توسعه و شواهد آزمون',tech)
schema=defaultdict(list)
for line in read('schema.txt').splitlines():
    if not line.strip():continue
    tbl,col,ty,size,null,ref=line.strip().split('|')
    if ty in ('varchar','char','nvarchar','nchar','varbinary','binary'):
        ty+='('+('max' if size=='-1' else str(int(size)//(2 if ty.startswith('n') else 1)))+')'
    schema[tbl].append((col,ty,'بله' if null=='1' else 'خیر',ref))
defs=dict(x.split(' ',1) for x in read('tables.txt').splitlines() if x.strip())
custom=[t for t in schema if not t.startswith(('Abp','__'))]
assert set(custom)==set(defs)
text=read('intro.txt')
for i in range(0,len(custom),14):
    text+='\n#فهرست جدول‌های اختصاصی   '+str(i+1)+' تا '+str(min(i+14,len(custom)))+'\n|جدول|کاربرد'
    for t in custom[i:i+14]:text+='\n|'+t+'|'+defs[t]
abp=[t for t in schema if t not in custom]
for i in range(0,len(abp),15):
    text+='\n#جدول‌های چارچوب و مهاجرت   '+str(i+1)+' تا '+str(min(i+15,len(abp)))+'\nنام فیزیکی و تعداد ستون‌ها از کاتالوگ SQL Server خوانده شده است. این جدول‌ها تحت مدیریت ماژول‌های چارچوب و EF Core هستند.\n|نام جدول|تعداد ستون|مسئولیت'
    for t in abp[i:i+15]:
        kind=next((v for a,v in [('__','نسخه ساختار'),('Tenant','سازمان و اتصال'),('Organization','واحد سازمانی'),('Permission','مجوز'),('Session','نشست'),('Audit','ممیزی'),('Entity','تاریخچه تغییر'),('Security','رویداد امنیتی')] if a in t),'هویت و نقش')
        text+=f'\n|{t}|{len(schema[t])}|{kind}'
for t in custom:
    fields=schema[t]
    for i in range(0,len(fields),21):
        text+='\n#'+t+('   ادامه' if i else '')+'\n@'+defs[t]+f'\nستون‌های {i+1} تا {min(i+21,len(fields))} از {len(fields)} ستون. ستون «تهی» امکان ذخیرهٔ NULL را نشان می‌دهد.\n|نام ستون|نوع SQL|تهی|جدول مرجع'
        for c,ty,n,r in fields[i:i+21]:
            if c=='TenantId':r='AbpTenants'
            text+='\n|'+'|'.join([c,ty,n,r])
        if i+21>=len(fields):
            text+='\n+نکتهٔ استفاده\n'+notes.get(t,'دامنهٔ دسترسی را با TenantId کنترل کنید. وجود رابطهٔ داده‌ای به‌تنهایی مجوز مشاهده یا تغییر این رکورد را صادر نمی‌کند.')
make('03-Database','فرهنگ داده‌ها و روابط',text)
