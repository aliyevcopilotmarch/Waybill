ელექტრონული ზედნადების სერვისის აღწერა 





ვერსია 4.0.4 





მომზადებულია სსიპ შემოსავლების სამსახურის 

საინფორმაციო ტექნოლოგიების ცენტრის მიერ 

2012-2023 წელი 





დოკუმენტის ისტორია: 



განხორციელებული ცვლილება 

თარიღი 

1. get\_waybills\_v1 მეთოდი დააბრუნებს ზედნადებებს სადაც, ავტორიზებული მომხმარებელი იქნება, როგორც მის მიერ 

შესყიდული ასევე მის მიერ გაყიდული ზედნადებები კონკრეტულ 

კომპანიასთან. 

03.10.2024 

2. get\_waybills\_v1 მეთოდის last\_update\_date\_s და last\_update\_date\_e პარამეტრების თარიღის სიზუსტე შეიცვალა დღის სიზუსტიდან 

საათის, წუთის დ წამის სიზუსტემდე. 

დაემატა save\_waybill მეთოდში goods\_list-ის და მისი „შვილობილი“ 

15.05.2024 

ველების ვალიდაცია. 

დაემატა მეთოდი get\_waybills\_v1 - აბრუნებს განახლების 

05.09.2023 

თარიღის მიხედვით ზედნადებებს. 

გამყიდველის ზედანდებების რეესტრის მეთოდს დაემატა ველი 

13.05.2014 

მყიდველის ზედანდებების რეესტრის მეთოდს დაემატა ველი 

13.05.2014 

დაემატა ახალი ფუნქცია, ფილტრის ველით 

16.05.2014 

დაემატა 

ახალი მეთოდები: ელექტრონული ზედნადების 

გადამზიდავისთვის გადაგზავნა; გადამზიდავის მიერ 

1.07.2014 

ზედნადები ველების გადმოგზავნა; გადამზიდავის მიერ 

ზედნადების დახურვა 

ფინანსთა მინისტრის N257 ბრძანების თანახმად დაემატა ხე-ტყის 

10.08.2015 

სასაქონლო ზედნადების კატეგორია 

დაემატა ზედნადების დადასტურება 

03.02.2016 

ფინანსთა მინისტრის 15.06.2016წლის N122 ბრძანების თანახმად 

შიცვალა ხე-ტყის კატეგორიის სასაქონლო ზედნადების ფორმა: გაუქმდა 21-ე ველი-„ფირნიშის ნომრები“. დაემატა ახალი VIII სვეტი 

01.08.2016 

პროდუქციის 

რეესტრში - „ფირნიშის ნომერი“. 

მედიკამენტების ზედნადების ინტერგირება 

15.03.2023 





დოკუმენტის შესახებ 





დოკუმენტის მიზანია: 

- 

აღწეროს ელექტრონული ურთიერთობის პროცესი; 

- 

აღწეროს ელექტრონული ურთიერთობის ტექნკური მოთხოვნები; 

- შემოსავლების სამსახურსა და სერვისის მომხმარებელს შორის 

მიღებული და შეთანხმებული იქნას ელექტრონული 

ურთიერთობების ტექნიკური სტანდარტი და პროტოკოლი; 

- მიღებული და შეთანხმებული იქნას ელექტრონული 

ურთუიერთობების პირობები. 





განმარტებები: 





1. შემოსავლების სამსახური - სსიპ შემოსავლების სამსახური; 2. სამუშაო საათები - შეუზღუდავი; 

3. გამყიდველი - „გადამხდელი პორტალი“-ს მომხმარებელი იურიდიული 

პირი; 

4. მყიდველი - ელექტრონული ზედნადების მიმღები იურიდიული ან 

ფიზიკური პირი; 

5. გააქტიურება - ტრანსპორტირების დაწყების აღიარება; 6. დასრულებული - მყიდველზე ჩაბარებული ელექტრონული ზედნადები. 



1 





შემოსავლების სამსახურის საინფორმაციო სისტემასთან დაკავშირება და 

ელექტრონული ურთიერთობის მეთოდი 



ელექტრონული ურთიერთობა უზრუნველყოფილი ვებ სერვისებით. 

ვებ სერვისის მისამართი: https://services.rs.ge/WayBillService/WayBillService.asmx 



ვებ სერვისის ტესტირებისას შეგიძლიათ გამოიყენოთ შემდეგი სატესტო მონაცემები: მომხმარებელი: 

tbilisi 

მომხმარებელი: satesto2 

პაროლი: 

123456 

პაროლი: 123456 

საიდენტიფიკაციო 

საიდენტიფიკაციო ნომერი: 

ნომერი: 

12345678910 

206322102 





პროცესის აღწერა 





ელექტრონული სასაქონლო ზედნადების წარმოება ითვალისწინებს 

ელექტრონული ზედანდების \(ხუთი ტიპის სასაქონლო ზედნადების\) გამოწერას, კორექტირებას, გაუქმებას, ტრანსპორტირების დაწყების ფაქტის აღიარებას, და 

ელექტრონული 

სასაქონლო 

ზედანდების 

რეესტრის 

წარმოებას. 

ასევე 

ითვალისწინებს, გადამხდელთან 

არსებული 

სასაქონლო 

კოდების, 

ნომენკლატურის შენარჩუნებას, 

მისი 

რეესტრის 

წარმოებას და 

დისტრიბუციისათვის განსაზღვრული სატრანსპორტო საშალებების აღრიცხვას. 

საქონლის მიწოდების სახიდან გამომდინარე ელექტრონული სასაქონლო 

ზედანადები არის ხუთი ტიპის: 

1. შიდა გადაზიდვა; 

2. მიწოდება ტრანსპორტირებით; 

3. მიწოდება ტრანსპორტირების გარეშე; 



2 





4. დისტრიბუცია \(მოიცავს ძირითად ზედნადებს და მასზე 

დამოკიდებულ ქვე-ზედნადებებს\); 5. 

საქონლის უკან დაბრუნება. 

ელექტრონული 

სასაქონლო 

ზედანდები 

იყენებს 

შემოსავლების 

სამსახურის საინფორმაციო სისტემაში არსებულ მონაცემთა ცნობარს; 1. მყიდველის \(მიმღების\) საიდენტიფიკაციო/პირადი ნომერი; 2. მყიდველის \(მიმღების\) დასახელება; 

3. დღგ-ს გადამხდელის შემოწმება; 

4. საქონლის 

დასახელება 

შტრიხოდების 

და 

კოდების 

ცნობარი 

ინდივიდუალურად გადამხდელის მიხედვით 

5. ზომის ერთეული. 

6. მძღოლის პირადი ნომრის შემოწმება 

7. სატრანსპორტო საშუალებების აღრიცხვის საშუალება. 





ელექტრონული სასაქონლო ზედნადების შევსების შემდეგ, ხდება მისი 

გააქტიურება \(ტრანსპორტირების დროის მითითებით\), რის შემდეგ 

ელექტრონულ სასაქონლო ზედნადებს ენიება უნიკალური ნომერი. 

ტრანსპორტირების დასრულების შემდეგ შესაძლებელია \(არა აუცილებელი\) საქონლის მიმღები პირის შესახებ მონაცემების შევსება და ელექტრონული 

სასაქონლო ზედნადების დასრულება. 

დისტრიბუციის შემთხვევაში, ძირითადი სასაქონლო ზედნადების 

ფარგლებში, შესაძლებელია, კონკრეტულ მყიდველებზე ქვე-ზედნადებების 

გამოწერა. 

იმ 

შემთხვევაში, როდესაც 

ტრანსპორტირება 

ხორციელდება 

გადამზიდავი კომპანიის საშუალებით, გამყიდველს აქვს საშუალება ორი სახის 

სასაქონლო ზედნადები \(მიწოდება ტრანსპორტირებით და შიდა გადაზიდვა\) გადააგზავნოს გადამზიდავ კომპანიასთან. გადამზიდავი კომპანია, მიღებულ 

ზედნადებზე, ახორციელებს მისთვის განკუთვნილი ველების შევსებას და 

ტრანსპორტირების დაწყების თარიღის მითითებით ააქტიურებს სასაქონლო 

ზედნადებს. გადამზიდავ კომპანიას აქვს საშუალება შეიტანოს ცვლილება 



3 





\(რედაქტირება\) მისთვის 

განკუთვნილი 

ველებში 

და 

ტრანსპორტირები დასრულების შემდეგ დაასრულოს სასაქონლო ზედნადები. 

ხე-ტყის სასაქონლო ზედნადების შემთხვევაში, საჭიროა, კატეგორია 

„ხე-ტყის“ განსაზღვრა. აღნიშნული ზედნადების შევსება სავალდებულოა შემდეგ 

საქონელზე: მრგვალ ხე-ტყეზე \(მორი\), მრგვალი ხე-ტყის \(მორის\) ან ხე- მცენარის 

პირველადი გადამუშავების პროდუქტზე, ხე-მცენარეზე; ერთ მეტრამდე სიგრძის 

დაკოტრილ მრგვალ ხე-ტყეზე. აღნიშნული სასაქონლო ზედნადების შევსებისას 

საჭიროა დამატებითი ველების შევსება: ხე-ტყის საქონლის წარმოშობის 

დოკუმენტის დასახელება; ნომერი; გაცემის თარიღი და ფირნიშის ნომრების 

რეესტრი. 

ხე-ტყის საქონლის ექსპორტისას, საბაჟო გამშვები პუნქტის მიერ ხორციელდება 

დოკუმენტის \(სასაქონლო ზედნადების\) დადასტურება, რის შემდეგაც 

სასაქონლო ზედნადებში ცვლილებების განხორციელება შეუძლებელია. 

სასაქონლო ზედნადებებიდან შესაძლებელია საგადასახადო ანგარიშ 

ფაქტურების შექმნა. 

გამყიდველის მხრიდან ხდება ზედნადების შევსება, რის შემდეგაც 

მყიდველს შეუძლია დაადასტუროს, ან არ დაეთანხმოს ზედნადებში შევსებულ 

ინფორმციას. „მივიღე“ და „არ ვეთანხმები“ ფუნქცია გამოიყენება მხოლოდ 

მყიდველ-გამყიდველს შორის ურთიერთობისთვის. 





სერვისის მომხმარებლის ადმინისტრირება: 





სერვისის ახალი მომხმარებლის შექმნა ხორციელდება შემოსავლების 

სამსახურის ელექტრონული სერვისების ავტორიზებული მომხმარებლის 

გვერდიდან. მომხმარებლის სახელის, მომხმარებლის პაროლის და სათანადო 

უფლებების \(დაშვებების\) განსაზღვრით. 



სერვისის მომხმარებლის მართვის მეთოდები: 4 





1. მომხმარებლის განახლება 

public bool update\_service\_user\(string user\_name, string user\_password, string ip, string name, string su, string sp\) 



გადაეცემა: 

user\_name - ელექტრონული დეკლარირების მომხმარებლის სახელი; user\_password - ელექტრონული დეკლარირების 

მომხმარებლისპაროლი; ip - საიდანც, მოხდება სერვისების 

გამოყენება; name - ობიექტის სახელი; su - სერვისის მომხმარებელი; sp - სერვისის მომხმარებლის პაროლი. 



აბრუნებს: 

ლოგიკურ ცვლადს - true იმ შემთხვევაში, თუ მომხმარებელის მონაცემები 

განახლდა, false იმ შემთხვევაში, თუ არ განახლდა ; 2. მომხმარებლების სიის გამოტანა 



public XmlNode get\_service\_users\(string user\_name, string user\_password\) გადაეცემა: user\_name - დეკლარირების მომხმარებლის სახელი; user\_password 

- დეკლარირების პაროლი; 



აბრუნებს: 

შემდეგი სახის Xml-ს 

<ServiceUsers> 

<ServiceUser> 

<ID>62</ID> 

<USER\_NAME>tbilisi</USER\_NAME> 

<UN\_ID>731937</UN\_ID> 

<IP>12.12.12.12</IP> 

<NAME>test\_wb</NAME> 

</ServiceUser> 

</ServiceUsers> 



5 





სადაც, ID - სერვისის მომხმარებლის ID-ია; USER\_NAME - მომხმარებლის სახელი; 

UN\_ID - გადამხდელის უნიკალური ნომერი; 

IP – IP მისამართი; 

NAME - მაღაზიის სახელი; 





3. მომხმარებლის პაროლის შემოწმება 



public bool chek\_service\_user\(string su, string sp, out int un\_id, out int s\_user\_id\) გადაეცემა: 

su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: 

un\_id - გადამხდელის უნიკალური ნომერი; s\_user\_id 

- სერვისის მომხმარებლის ID-ია; 



სერვისის ცნობარის მიღება: 



სისტემა იყენებს შემდეგი სახის ცნობარებს: აქციზური საქონლის კოდები, სასაქონლო ზედნადებების 

ტიპის გამოტანა, საქონლის ერთეულების გამოტანა, ტრანსპორტირების ტიპის 

გამოტანა. 



1. აქციზური საქონლის კოდები 





public XmlNode get\_akciz\_codes \(string su, string sp\) გადაეცემა: 



6 





su - სერვისის მომხმარებელი; sp 

- სერვისის პაროლი; 





აბრუნებს: 

შემდეგი სახის Xml-ს 

<AKCIZ\_CODES> 

<AKCIZ\_CODE> 

<ID>224</ID> 

<TITLE>ეთილის სპირტი\(2207\)\_ლიტრი \_ \(2.6\)</TITLE> 

<MEASUREMENT>ლიტრი</MEASUREMENT> 

<SAKON\_KODI>2207</SAKON\_KODI> <AKCIS\_GANAKV>2.6</AKCIS\_GANAKV> 

</AKCIZ\_CODE> 

</AKCIZ\_CODES> 





სადაც, ID – აქციზის ID; 

TITLE - აქციზური საქონლის დასახელება; 

MEASUREMENT - ზომის ერთეული 

SAKON\_KODI - აქციზის კოდი 

AKCIS\_GANAKV- აქციზის განაკვეთი 



2. სასაქონლო ზედნადებების ტიპების გამოტანა 



public XmlNode get\_waybill\_types\(string su, string sp\) გადაეცემა: 

su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: 

შემდეგი სახის Xml-ს 





<WAYBILL\_TYPES> 



7 





<WAYBILL\_TYPE> 

<ID>6</ID> 

<NAME>ქვე-ზედნადები</NAME> 

</WAYBILL\_TYPE> 



</WAYBILL\_TYPES> 

სადაც: ID – ზედნადების ტიპის ID; 

NAME - ტიპის დასახელება; 



3. საქონლის ერთეულების გამოტანა 





public XmlNode get\_waybill\_units\(string su, string sp\) გადაეცემა: 

su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: შემდეგი სახის Xml-ს 

<WAYBILL\_UNITS> 

<WAYBILL\_UNIT><ID>1</ID> 

<NAME>ცალი</NAME> 

</WAYBILL\_UNIT> 

</WAYBILL\_UNITS> სადაც, 

ID – ერთეულის ID; 

NAME - დასახელება; 



8 





4. ტრანსპორტირების ტიპის გამოტანა 





public XmlNode get\_trans\_types\(string su, string sp\) გადაეცემა: su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: შემდეგი სახის Xml-ს 

<TRANSPORT\_TYPES> <TRANSPORT\_TYPE> 

<ID>1</ID> 

<NAME>დასახელება</NAME> 

</TRANSPORT\_TYPE> 

</TRANSPORT\_TYPES> სადაც, ID – 

ტრასნპორტირების ტიპის 

ID; NAME - დასახელება; 



5. ხეტყის ტიპების გამოტანა 





public XmlNode 

get\_wood\_types\(string 

su, 

string 

sp\) 

გადაეცემა: 

su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: შემდეგი სახის Xml-ს 

<WOOD\_TYPES> 

< WOOD\_TYPES > 

<ID>1</ID> 

<NAME>დასახელება</NAME> 

<DESCRIPTION>დასახელება< 

/DESCRIPTION> 

</ WOOD\_TYPES> 

</ WOOD\_TYPES > 



სერვისის ელექტრონული სასაქონლო ზედნადების წარმოების მეთოდები: 9 





სასაქონლო ზედნადებების ძირითადი ფუნქციები: 1. ზედნადების შენახვა 

public XmlNode save\_waybill\(string su, string sp, XmlNode waybill\) გადაეცემა: su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 

შემდეგი სახის Xml-ი 

<WAYBILL> 

<SUB\_WAYBILLS></SUB\_WAYBILLS> 

<GOODS\_LIST> 

<GOODS> 

<ID>0</ID> 

<W\_NAME>წამალი \#001</W\_NAME> 

<UNIT\_ID>1</UNIT\_ID> 

<UNIT\_TXT>წამალი</UNIT\_TXT> 

<QUANTITY>5</QUANTITY> 

<PRICE>4</PRICE> 

<STATUS>1</STATUS> 

<AMOUNT>20</AMOUNT> 

<BAR\_CODE>psp101</BAR\_CODE> 

<A\_ID>0</A\_ID> 

<VAT\_TYPE>1</VAT\_TYPE> 

<QUANTITY\_EXT>5</QUANTITY\_EXT> 

<WOOD\_LABEL>asd</ WOOD\_LABEL> 

<W\_ID>1</ W\_ID > 

</GOODS> 

<GOODS> 

<ID>109416</ID> 

<W\_NAME>წამალი \#002</W\_NAME> 

<UNIT\_ID>1</UNIT\_ID> 

<UNIT\_TXT>წამალი</UNIT\_TXT> 

<QUANTITY>5</QUANTITY> <PRICE>3</PRICE> 

<STATUS>1</STATUS> <AMOUNT>15</AMOUNT> 

<BAR\_CODE>psp102</BAR\_CODE> <A\_ID>0</A\_ID> 

<VAT\_TYPE>0</VAT\_TYPE> 

<QUANTITY\_EXT>5</QUANTITY\_EXT> 

<WOOD\_LABEL>asd</ WOOD\_LABEL> 

<W\_ID>1</ W\_ID > 

</GOODS> 

</GOODS\_LIST> 

10 





<WOOD\_DOCS\_LIST> 

<WOODDOCUMENT> 

<ID>0</ID> 

<DOC\_N>ხე1</DOC\_N> 

<DOC\_DATE>2012-03-09T12:15:21</DOC\_DATE> 

<DOC\_DESC>ლიცენზია</ DOC\_DESC > 

<STATUS>1</STATUS> </WOODDOCUMENT> 

<WOODDOCUMENT> 

<ID>0</ID> 

<DOC\_N>ხე2</DOC\_N> 

<DOC\_DATE>2012-03-09T12:15:21</DOC\_DATE> 

<DOC\_DESC>ლიცენზია</ DOC\_DESC > 

<STATUS>1</STATUS> 

</WOODDOCUMENT> 



</WOOD\_DOCS\_LIST> 

<ID>0</ID> 

<TYPE>2</TYPE> 

<BUYER\_TIN>12345678910</BUYER\_TIN> 

<CHEK\_BUYER\_TIN>0</CHEK\_BUYER\_TIN> 

<BUYER\_NAME>გიორგი გიორგაძე</BUYER\_NAME> 

<START\_ADDRESS>თბილისი, საბურთალოს ქუჩა</START\_ADDRESS> 

<END\_ADDRESS>თბილისი, გულუას ქუჩა</END\_ADDRESS> 

<DRIVER\_TIN>1</DRIVER\_TIN> 

<CHEK\_DRIVER\_TIN></CHEK\_DRIVER\_TIN> 

<DRIVER\_NAME>ირაკლი</DRIVER\_NAME> 

<TRANSPORT\_COAST>0</TRANSPORT\_COAST> 

<RECEPTION\_INFO></RECEPTION\_INFO> 

<RECEIVER\_INFO></RECEIVER\_INFO> 

<DELIVERY\_DATE></DELIVERY\_DATE> 

<STATUS>1</STATUS> 

<SELER\_UN\_ID>731937</SELER\_UN\_ID> 

<PAR\_ID></PAR\_ID> 

<FULL\_AMOUNT>35</FULL\_AMOUNT> 

<CAR\_NUMBER></CAR\_NUMBER> 

<WAYBILL\_NUMBER>0000014722</WAYBILL\_NUMBER> 

<S\_USER\_ID>20350</S\_USER\_ID> 11 





<BEGIN\_DATE>2012-03-09T12:15:21</BEGIN\_DATE> 

<TRAN\_COST\_PAYER>1</TRAN\_COST\_PAYER> 

<TRANS\_ID>1</TRANS\_ID> 

<TRANS\_TXT>სატვირთო მანქანა</TRANS\_TXT> 

<COMMENT></COMMENT> 

<CATEGORY><CATEGORY > 

<IS\_MED></IS\_MED> 

<WOOD\_LABELS><WOOD\_DOC\_LABELS > ამოღებულია 2016.08.01 

</WAYBILL> 

სადაც: 

ID - ზედნადების ID, გადაეცემა 0 თუ იქმნება ახალი; TYPE - ზედნადების ტიპი; 

BUYER\_TIN - მყიდველის პირადი ან საიდენტიფიკაციო ნომერი 

CHEK\_BUYER\_TIN –თუ უცხოელია 0 თუ საქართველოს მოქალაქე 1 

BUYER\_NAME - მყიდველის სახელი 

START\_ADDRESS - ტრანსპორტირების დაწყების ადგილი 

END\_ADDRESS -ტრანსპორტირების დასრულების ადგილი 

DRIVER\_TIN - მძღოლის პირადი ნომერი 

CHEK\_DRIVER\_TIN -–თუ უცხოელია 0 თუ საქართველოს მოქალაქე 1 

DRIVER\_NAME -მძღოლის სახელი 

TRANSPORT\_COAST -ტრანსპორტირების ღირებულება 

RECEPTION\_INFO - მიმწოდებლის ინფორმაცია 

RECEIVER\_INFO - მიმღების ინფორმაცია 

DELIVERY\_DATE - მიწოდების თარიღი, ივსება უკვე არსებული 

ზედნადების დასრულების წინ 

STATUS - ზედნადების სტატუსი: 0-შენახული 1-აქტივირებული 2 

დასრულებული 

SELER\_UN\_ID 

- 

გამყიდველის 

უნიკალური 

ნომერი. 

გიბრუნებთ 

chek\_service\_user 

PAR\_ID - მშობელი ზედნადების ID ქვე ზედნადების დროს TYPE=6 

CAR\_NUMBER - მანქანის ნომერი 

BEGIN\_DATE - ტრანსპორტირების დაწყების თარიღი 

TRAN\_COST\_PAYER - ტრანსპორტირების ღირებულებას თუ 

იხდის მყიდველი - 1; გამყიდველი - 2; 

12 





TRANS\_ID - ტრანსპორტის ტიპის id 

TRANS\_TXT - ტრანსპორტირების ტიპი, თუ არჩეულია „სხვა“TRANS\_ID=4 

COMMENT - კომენტარი, შენიშვნა 

CATEGORY - ცარიელი ან 0 :ჩვეულებრივი ; 1 ხე 

IS\_MED - ცარიელი ან 0 :ჩვეულებრივი ; 1 მედიკამენტი 

WOOD\_LABELS - ფირნიშის ნომერი 

ID - ზედნადებში საქონლის ჩანაწერის ID \(გადაეცემა 0 თუ იქმნება ახალი\) \(თუ ტეგი/ველი არ გადაეცა ან გადაეცა ცარიელი, ავტომატურად ნიშნავს 0-ს\) W\_NAME - საქონლის სახელი \(სავალდებულო\) UNIT\_ID - ერთეულის ID \(სავალდებულო\) 

UNIT\_TXT - ერთეულის სახელი აუცილებელია როდესაც UNIT\_ID=99 

\(„სხვა“\) 

QUANTITY - რაოდენობა\(სავალდებულო\) 

PRICE - ფასი \(სავალდებულო\) 

STATUS – 1 ან -1 თუ გადაეცით -1 შესაბამისი საქონელი წაიშლება 

AMOUNT - თანხა \(სავალდებულო\) 

BAR\_CODE - შტრიხკოდი, მედიკამენტის შემთხვევაში „მედიკამენტის 

სარეგისტრაციო N“ \(სავალდებულო\) 

A\_ID - აქციზის ID. თუ აქციზური არ არის გადაეცით 0. 

\(თუ ტეგი/ველი არ გადაეცა ან გადაეცა ცარიელი, ავტომატურად ნიშნავს 0-ს\) 

VAT\_TYPE - დაბეგვრის ტიპი. 

\(თუ ტეგი/ველი არ გადაეცა ან გადაეცა ცარიელი, ავტომატურად ნიშნავს 0-ს\) 

DOC\_N - ხე-ტყის დოკუმენტის ნომერი 

DOC\_DESC - ხე-ტყის დოკუმენტის დასახელება DOC\_DATE 

- ხე-ტყის დოკუმენტის თარიღი 



save\_invoice ფუნქციით გამოიწერება ანგარიშ-ფაქტურა, გადაეცემა შემდეგი მნიშვნელობები: 

0 - ჩეულებრივი; 1 - ნულოვალი; 2 - დაუბეგრავი 

QUANTITY\_EXT- დამხმარე რაოდენობა \(არა აუცილებელი ველი\) 13 





აბრუნებს: შემდეგი სახის Xml-ს 

<RESULT> 

<STATUS>0</STATUS> 

<ID>1551</ID> 

<GOODS\_LIST> 

<GOODS> 

<ERROR>-1</ERROR> 

<ID>0</ID> 

<W\_NAME>ჩანთა</W\_NAME> 

<UNIT\_ID>99</UNIT\_ID> 

<UNIT\_TXT>test</UNIT\_TXT> 

<QUANTITY>5</QUANTITY> 

<PRICE>4</PRICE> 

<AMOUNT>20</AMOUNT> 

<BAR\_CODE>1</BAR\_CODE> 

<A\_ID/> 

<STATUS>1</STATUS> 

</GOODS> 

</GOODS\_LIST> 

</RESULT> 



სადაც: 

STATUS – 0 ზედნადები შეინახა. უარყოფითი ცვლადის შემთხვევაში 

შესაბამისი შეცდომაა. შეცდომების კოდები იხილეთ get\_error\_codes ფუნქციით. 

თუ STATUS-ში იყო შეცდომა ზედნადები არ შეინახება, წინააღმდეგ 

შემთხვევაში დაგიბრუნებთ ზედნადების ID-ს. 

იმ შემთხვევაში, თუ ზედნადები არ შეინახა, არ შეინახავს სასაქონლოს სიას, რის შემდეგაც ERROR-ში დაფიქსირდება შესაბამისი შეცდომა. აღნიშნული 

სასაქონლო სია შეგიძლიათ იხილოთ GOODS\_LIST-ში. 

თუ ზედნადები შეინახა GOODS\_LIST-ში იქნება საქონლის სია თავისი 

ჩანაწერის ID ნომრებით. 



2. ზედნადებების გამოტანა 

public XmlNode get\_waybill\(string su, string sp, int waybill\_id\) გადაეცემა: 

su - სერვისის მომხმარებელი; 

sp 

- 

სერვისის 

მომხმარებლის 

პაროლი; 

14 





waybill\_id - ზედნადების ID 

აბრუნებს: 

აბრუნებს შემდეგი სახის XML-ს 

<WAYBILL> 

<SUB\_WAYBILLS> 

<SUB\_WAYBILL> 

<ID>1670</ID> 

<WAYBILL\_NUMBER>0000000002/1</WAYBILL\_NUMBER> 

</SUB\_WAYBILL> 

</SUB\_WAYBILLS> 

<GOODS\_LIST> 

<GOODS> 

<ID>2774</ID> 

<W\_NAME>შაქარი</W\_NAME> 

<UNIT\_ID>2</UNIT\_ID> 



<QUANTITY>1000</QUANTITY> 

<PRICE>1</PRICE> 

<AMOUNT>1000</AMOUNT> 

<BAR\_CODE>01</BAR\_CODE> 

<QUANTITY\_EXT>5</QUANTITY\_EXT> 

<WOOD\_LABEL>asd</ WOOD\_LABEL> 

<W\_ID>1</ W\_ID > 

</GOODS> 

</GOODS\_LIST> 

<WOOD\_DOCS\_LIST> 

<WOODDOCUMENT> 

<ID>0</ID> 

<DOC\_N>ხე1</DOC\_N> 

<DOC\_DATE>2012-03-09T12:15:21</DOC\_DATE> 

<DOC\_DESC>ხელშეკრულება</ DOC\_DESC > 

<STATUS>1</STATUS> </WOODDOCUMENT> 

</WOOD\_DOCS\_LIST> 

<ID>1669</ID> 

<TYPE>4</TYPE> 

<CREATE\_DATE>2012-02-06T16:16:41</CREATE\_DATE> 

<BUYER\_TIN></BUYER\_TIN> 

<CHEK\_BUYER\_TIN>0</CHEK\_BUYER\_TIN> 

<BUYER\_NAME></BUYER\_NAME> 

15 





<START\_ADDRESS>თბილისი, საბურთალოს ქუჩა</START\_ADDRESS> 

<END\_ADDRESS></END\_ADDRESS> 

<DRIVER\_TIN>11111111111</DRIVER\_TIN> 

<CHEK\_DRIVER\_TIN>0</CHEK\_DRIVER\_TIN> 

<DRIVER\_NAME>ბახვა ხორავა</DRIVER\_NAME> 

<TRANSPORT\_COAST>0</TRANSPORT\_COAST> 

<RECEPTION\_INFO></RECEPTION\_INFO> 

<RECEIVER\_INFO></RECEIVER\_INFO> 

<DELIVERY\_DATE></DELIVERY\_DATE> 

<STATUS>-2</STATUS> 

<SELER\_UN\_ID>731937</SELER\_UN\_ID> 

<ACTIVATE\_DATE>2012-02-06T16:16:41</ACTIVATE\_DATE> 

<PAR\_ID></PAR\_ID> 

<FULL\_AMOUNT>1000</FULL\_AMOUNT> 



<CAR\_NUMBER>aaa555</CAR\_NUMBER> 

<WAYBILL\_NUMBER>0000000002</WAYBILL\_NUMBER> 

<CLOSE\_DATE>2012-02-06T16:22:43</CLOSE\_DATE> 

<S\_USER\_ID>0</S\_USER\_ID> 



<BEGIN\_DATE>2012-02-06T16:16:38</BEGIN\_DATE> 

<TRAN\_COST\_PAYER>2</TRAN\_COST\_PAYER> 

<TRANS\_ID>1</TRANS\_ID> 

<TRANS\_TXT></TRANS\_TXT> 

<COMMENT>კომენტარი</COMMENT> 

<CATEGORY >< CATEGORY > 

<IS\_MED >< IS\_MED > 

<WOOD\_LABELS><WOOD\_DOC\_LABELS > 

<CUST\_STATUS>< CUST\_STATUS > 

<CUST\_NAME>< CUST\_NAME > 

</WAYBILL> 





სადაც, ID - ზედნადების უნიკალური ნომერი; TYPE - ზედნადების ტიპი; 

CREATE\_DATE – შექმნის თარიღი; 

BUYER\_TIN - მყიდველის პირადი ან საიდენტიფიკაციო ნომერი; CHEK\_BUYER\_TIN –თუ უცხოელია 0, თუ საქართველოს მოქალაქე 1; BUYER\_NAME - მყიდველის სახელი; 

16 





START\_ADDRESS - ტრანსპორტირების დაწყების ადგილი; END\_ADDRESS -ტრანსპორტირების დასრულების ადგილი; DRIVER\_TIN - მძღოლის პირადი ნომერი; 

CHEK\_DRIVER\_TIN -თუ უცხოელია 0, თუ საქართველოს მოქალაქე 1; DRIVER\_NAME -მძღოლის სახელი 

TRANSPORT\_COAST -ტრანსპორტირების ღირებულება; RECEPTION\_INFO - მიმწოდებლის ინფორმაცია; RECEIVER\_INFO - მიმღების ინფორმაცია; 

DELIVERY\_DATE - მიწოდების თარიღი; 

STATUS - ზედნადების სტატუსი; 

SELER\_UN\_ID - გამყიდველის უნიკალური ნომერი; ACTIVATE\_DATE - აქტივაციის თარიღი; 

PAR\_ID - მშობელი ზედნადების ID ქვე ზედნადების დროს; FULL\_AMOUNT-ზედნადების სრული თანხა; 

CAR\_NUMBER - მანქანის ნომერი; 

WAYBILL\_NUMBER - ზედნადების ნომერი; 

CLOSE\_DATE - ზედნადების დასრულების თარიღი; S\_USER\_ID - სერვისის მომხმარებლის ID; 

BEGIN\_DATE - ტრანსპორტირების დაწყების თარიღი; TRAN\_COST\_PAYER - ტრანსპორტირების ღირებულებას თუ 

იხდის მყიდველი - 1; გამყიდველი - 2; 

TRANS\_ID - ტრანსპორტის ტიპის ID 

TRANS\_TXT - ტრანსპორტირების ტიპი, თუ არჩეულია „სხვა“ 

COMMENT - კომენტარი 

CUST\_STATUS – 1:საბაჟოს მიერ დადასტურებული; 2:უარყოფილი 

CUST\_NAME - საბაჟოს სახელი 

CATEGORY – 1:ხე ; 0 ან ცარიელი : ჩვეულებრივი 





// GOODS 

ID - საქონლის ID გადაეცემა 0 თუ ახალი იქმნება; W\_NAME - საქონლის სახელი; 

17 





UNIT\_ID - ერთეულის ID; 

UNIT\_TXT - ერთეულის სახელი; 

QUANTITY - რაოდენობა 

QUANTITY\_EXT- დამხმარე რაოდენობა \(აუცილებელი ველი\) PRICE - ფასი; 

AMOUNT - თანხა; 

BAR\_CODE - შტრიხკოდი; 

A\_ID - აქციზის ID 

W\_ID- ხეტყის ტიპის ID 



VAT\_TYPE - დაბეგვრის ტიპი. გადაეცემა შემდეგი მნიშვნელობები 0 - 

ჩვეულებრივი; 1 - ნულოვანი; 2 - დაუბეგრავი. 



// SUB\_WAYBILL 

ID - ქვე ზედნადების ID 

WAYBILL\_NUMBER - ქვეზედნადების ნომერი 

3. გამყიდველის მიერ გამოწერილი ზედნადებების სია \(გამყიდველის მხარე\) public XmlNode get\_waybills\(string su, string sp, string itypes, string buyer\_tin, 

string 

statuses, 

string car\_number, 

DateTime begin\_date\_s, 

DateTimebegin\_date\_e, 

DateTime create\_date\_s, 

DateTime create\_date\_e, 

string driver\_tin, 

DateTimedelivery\_date\_s, 

DateTime 

delivery\_date\_e, decimal 

full\_amount, 

string 

waybill\_number, 

DateTime 

close\_date\_s, 

DateTime 

close\_date\_e, 

18 





strings\_user\_ids, string 

comment\) 



გადაეცემა: 

su - სერვისის მომხმარებელი; 

sp - სერვისის პაროლი; 

types - ზედნადების ტიპები გამოყოფილი „ , “ -ით 

buyer\_tin - მყიდველის პირადი ნომერი ან საიდენტიფიკაციო კოდი 

statuses -ზედნადების სტატუსები გამოყოფილი „ , “- ით car\_number 

- მანქანის ნომერი 

begin\_date\_s - ზედნადების ტრანსპორტირების თარიღის შუალედის 

დასაწყისი 

begin\_date\_e - ტრანსპორტირების დაწყების თარიღის შუალედის 

დასასრული 

create\_date\_s - ზედნადების შექმნის თარიღის პერიოდის დასაწყისი 

create\_date\_e - შექმნის თარიღი შუალედის დასასრული 

driver\_tin - მძღოლის პირადი ნომერი ან სადიენფიკაციო კოდი 

delivery\_date\_s - მიტანის თარიღი შუალედის დასაწყისი 

delivery\_date\_e - მიტანის თარიღი შუალედის დასასრული 

full\_amount - მთლიანი თანხა 

waybill\_number - ზედნადების ნომერი 

close\_date\_s - დახურვის თარიღი შუალედის დასაწყისი 

close\_date\_e - დახურვის თარიღი შუალედის დასასრული 

s\_user\_id - სერვისის მომხმარებლის id-ები გამოყოფილი 

‘,’-ით comment - კომენტარი 





აბრუნებს: შემდეგი სახის xml-ს 

<WAYBILL\_LIST> 

<WAYBILL> 

<ID>1668</ID> 

<TYPE>1</TYPE> 

<CREATE\_DATE>2012-02-06</CREATE\_DATE> 

<BUYER\_NAME>გიორგი გიორგაძე</ BUYER\_NAME > 19 





<START\_ADDRESS>თბილისი, საბურთალოს ქუჩა</START\_ADDRESS> 

<END\_ADDRESS>თბილისი, ნუცუბიძის ქუჩა</END\_ADDRESS> 

<DRIVER\_TIN>12345678910</ DRIVER\_TIN > 

<TRANSPORT\_COAST>0</TRANSPORT\_COAST> 

<RECEPTION\_INFO>ინფორმაცია</RECEPTION\_INFO> 

<RECEIVER\_INFO>ინფორმაცია</ RECEIVER\_INFO > 

<DELIVERY\_DATE>2012-02-06</ DELIVERY\_DATE > 

<STATUS>0</STATUS> 

<ACTIVATE\_DATE>2012-02-06</ACTIVATE\_DATE> 

<PAR\_ID></PAR\_ID> 

<FULL\_AMOUNT>3</FULL\_AMOUNT> 

<CAR\_NUMBER>BBB123</ CAR\_NUMBER > 

<WAYBILL\_NUMBER>0000000003</WAYBILL\_NUMBER> 

<CLOSE\_DATE>2012-02-06</CLOSE\_DATE> 

<S\_USER\_ID>0</S\_USER\_ID> 

<BEGIN\_DATE>2012-02-06</BEGIN\_DATE> 

<WAYBILL\_COMMENT>sdfg</ WAYBILL\_COMMENT > 

<BUYER\_ST>0</ BUYER\_ST > 

</WAYBILL> 

</WAYBILL\_LIST> 



სადაც: Id - ზედნადების Id type - ზედნადების ტიპი 

create\_date - შექმნის თარიღი 

buyer\_tin - მყიდველის პ/ნ ან ს/ნ 

buyer\_name- მყიდველის დასახელება 

start\_address - ტრანსპორტირების დაწყების ადგილი 

end\_address - ტრანსპორტირების დასრულების ადგილი 

driver\_tin - მძღოლის პირადი ნომერი 

transport\_coast - ტრანსპორტირების ღირებულება 

reception\_info - მიმწოდებლის ინფრომაცია 

receiver\_info - მიმღების ინფორმაცია 

delivery\_date - მიწოდების თარიღი 

status - ზედნადების სტატუსი 

activate\_date - გააქტიურების თარიღი 

par\_id - ძირითადის id 

full\_amount - მთლიანი თანხა 

20 





car\_number - მანქანის ნომერი 

waybill\_number - ზედნადების ნომერი 

close\_date - დასრულების თარიღი 

s\_user\_id - სერვისის მომხმარებლის ID 

begin\_date - ტრანსპორტირების დაწყების თარიღი 

waybill\_comment - კომენტარი 

buyer\_st – \(0\) სტატუსის გარეშე \(1\) მიკრო ბიზნესის სტატუსი; \(2\) მცირე 

ბიზნესის სტატუსი; 



5. მყიდველის მიერ მიღებული ზედნადებებისსია \(მყიდველის მხარე\) public XmlNode get\_buyer\_waybills \(string su, string sp, string itypes, string seller\_tin, string statuses, string 

car\_number, 

DateTime? begin\_date\_s, 

DateTime? begin\_date\_e, 

DateTime? create\_date\_s, 

DateTime? 

create\_date\_e, 

string 

driver\_tin, 

DateTime? delivery\_date\_s, 

DateTime? delivery\_date\_e, 

decimal? full\_amount, string 

waybill\_number, 

DateTime? close\_date\_s, 

DateTime? 

close\_date\_e, 

string 

s\_user\_ids, 

string 

comment\) 

გადაეცემა: 

su - სერვისის მომხმარებელი; 

sp - სერვისის პაროლი; 

21 





itypes - ზედნადების ტიპი ები გამოყოფილი „ , “ით 

seller\_tin - გამყიდველის პირადი ნომერი ან საიდენტიფიკაციო კოდი 

statuses - სტატუსები გამოყოფილი „ , “ით მაგალითი ერთი 

სტატუსის შემთხვევაში: ,1, მაგალითი რამდენიმე სტატუსის 

შემთხვევაში: ,1,2, 

Statuses მნიშვნელობები: 

0 - შენახული; 

1 - აქტიური; 



2 - დასრულებული; 

8 - გადამზიდავთან გადაგზავნილი; 



-1 - წაშლილი; 

-2 - გაუქმებული; 

car\_number - მანქანის ნომერი 

begin\_date\_s - დაწყების თარიღი შუალედის დასაწყისი 

begin\_date\_e - დაწყების თარიღი შუალედის დასასრული 

create\_date\_s - შექმნის თარიღი შუალედის დასაწყისი 

create\_date\_e - შექმნის თარიღი შუალედის დასასრული 

driver\_tin - მძღოლის პირადი ნომერი ან სადიენფიკაციო ნომერი 

delivery\_date\_s - მიტანის თარიღი შუალედის დასაწყისი 

delivery\_date\_e - მიტანის თარიღი შუალედის დასასრული 

full\_amount 

- მთლიანი თანხა 

waybill\_number- ზედნადების ნომერი 

close\_date\_s - დახურვის თარიღი შუალედის დასაწყისი 

close\_date\_e - დახურვის თარიღი შუალედის დასასრული 

s\_user\_id - სერვისის მომხმარებლის id-ები გამოყოფილი ‘,’- 

ით 



აბრუნებს: 

შემდეგი სახის xml-ს 

<WAYBILL\_LIST> 

22 





<WAYBILL> 

<ID>1668</ID> 

<TYPE>1</TYPE> 

<CREATE\_DATE>2012-02-06</CREATE\_DATE> 

<BUYER\_NAME>გიორგი გიორგაძე</ BUYER\_NAME > 

<SELLER\_NAME>ირაკლი</ SELLER\_NAME > 

<SELLER\_TIN>12345678910</ SELLER\_ TIN > 

<START\_ADDRESS>თბილისი, საბურთალოს ქუჩა</START\_ADDRESS> 

<END\_ADDRESS>თბილისი, ნუცუბიძის ქუჩა</END\_ADDRESS> 

<DRIVER\_TIN>12345678910</ DRIVER\_TIN > 

<TRANSPORT\_COAST>0</TRANSPORT\_COAST> 

<RECEPTION\_INFO>ინფორმაცია</RECEPTION\_INFO> 

<RECEIVER\_INFO>ინფორმაცია</ RECEIVER\_INFO > 

<DELIVERY\_DATE>2012-02-06</ DELIVERY\_DATE > 

<STATUS>0</STATUS> 

<ACTIVATE\_DATE>2012-02-06</ACTIVATE\_DATE> 

<PAR\_ID></PAR\_ID> 

<FULL\_AMOUNT>3</FULL\_AMOUNT> 

<CAR\_NUMBER>BBB123</ CAR\_NUMBER > 

<WAYBILL\_NUMBER>0000000003</WAYBILL\_NUMBER> 

<CLOSE\_DATE>2012-02-06</CLOSE\_DATE> 

<S\_USER\_ID>0</S\_USER\_ID> 

<BEGIN\_DATE>2012-02-06</BEGIN\_DATE> 

<WAYBILL\_COMMENT>კომენტარი</ WAYBILL\_COMMENT > 

<SELLER\_ST>0</ SELLER\_ST > 

</WAYBILL> 

</WAYBILL\_LIST> 



სადაც: Id - ზედნადების Id 

type - ზედნადების ტიპი 

create\_date - შექმნის თარიღი 

buyer\_tin - მყიდველის პ/ნ ან ს/ნ 

buyer\_name - მყიდველის დასახელება 

seller\_tin – გამყიდველის კოდი 

seller\_name -გამყიდველის დასახელება 

23 





start\_address - ტრანსპორტირების დაწყების ადგილი 

end\_address - ტრანსპორტირების დასრულების ადგილი 

driver\_tin - მძღოლის პირადი ნომერი 

transport\_coast - ტრანსპორტირების ღირებულება 

reception\_info - მიმწოდებლის ინფორმაცია 

receiver\_info - მიმღების ინფორმაცია 

delivery\_date - მიწოდების თარიღი 

status - ზედნადების სტატუსი 

activate\_date - გააქტიურების თარიღი 

par\_id - ძირითადის id 

full\_amount - მთლიანი თანხა 

car\_number - მანქანის ნომერი 

waybill\_number - ზედნადების ნომერი 

close\_date - დასრულების თარიღი 

s\_user\_id - სერვისის მომხმარებლის ID 

begin\_date - ტრანსპორტირების დაწყების თარიღი 

seller\_st – \(0\) სტატუსის გარეშე \(1\) მიკრო ბიზნესის სტატუსი; \(2\) მცირე 

ბიზნესის სტატუსი; 



6. 

გამყიდველის მიერ გამოწერილი ზედნადებების სია პარამეტრების ფილტრით 

\(გამყიდველის მხარე\) 

public XmlNode get\_waybills\_ex \(string su, string sp, string itypes, string buyer\_tin, 

string 

statuses, 

string 

car\_number, 

DateTime? begin\_date\_s, 

DateTime? begin\_date\_e, 

DateTime? create\_date\_s, 

DateTime? create\_date\_e, 

string driver\_tin, 

DateTime? delivery\_date\_s, 

DateTime? delivery\_date\_e, 

decimal? full\_amount, 

string waybill\_number, 

DateTime? close\_date\_s, 

24 





DateTime? close\_date\_e, 

string s\_user\_ids, 

string comment, 

int is\_confirmed\) 





გადაეცემა: 

su - სერვისის მომხმარებელი; 

sp - სერვისის პაროლი; 

itypes - ზედნადების ტიპები გამოყოფილი „ , “ -ით 

buyer\_tin - მყიდველის პირადი ნომერი ან საიდენტიფიკაციო 

კოდი statuses - სტატუსები გამოყოფილი „ , “- ით 

car\_number - მანქანის ნომერი 

begin\_date\_s - დაწყების თარიღი შუალედის დასაწყისი 

begin\_date\_e - დაწყების თარიღი შუალედის დასასრული; create\_date\_s - შექმნის თარიღი შუალედის დასაწყისი 

create\_date\_e - შექმნის თარიღი შუალედის დასასრული 

driver\_tin - მძღოლის პირადი ნომერი ან სადიენფიკაციო კოდი 

delivery\_date\_s - მიტანის თარიღი შუალედის დასაწყისი 

delivery\_date\_e - მიტანის თარიღი შუალედის დასასრული 

full\_amount - მთლიანი თანხა 

waybill\_number - ზედნადების ნომერი 

close\_date\_s - დახურვის თარიღი შუალედის დასაწყისი 

close\_date\_e - დახურვის თარიღი შუალედის დასასრული 

s\_user\_id - სერვისის მომხმარებლის id-ები გამოყოფილი 

‘,’-ით comment - კომენტარი; 

is\_confirmed – 0-დაუდასტურებლები; 1-დადასტურებულები; - 1 

უარყოფილები 



აბრუნებს: 

შემდეგი სახის xml-ს 

<WAYBILL\_LIST> 

<WAYBILL> 

<ID>1668</ID> 

25 





<TYPE>1</TYPE> 

<CREATE\_DATE>2012-02-06</CREATE\_DATE> 

<BUYER\_NAME>გიორგი გიორგაძე</ BUYER\_NAME > 

<START\_ADDRESS>თბილისი, საბურთალოს ქუჩა</START\_ADDRESS> 

<END\_ADDRESS>თბილისი, ნუცუბიძის ქუჩა</END\_ADDRESS> 

<DRIVER\_TIN>12345678910</ DRIVER\_TIN > 

<TRANSPORT\_COAST>0</TRANSPORT\_COAST> 

<RECEPTION\_INFO>ინფორმცია</RECEPTION\_INFO> 

<RECEIVER\_INFO>ინფორმაცია</ RECEIVER\_INFO > 

<DELIVERY\_DATE>2012-02-06</ DELIVERY\_DATE > 

<STATUS>0</STATUS> 

<ACTIVATE\_DATE>2012-02-06</ACTIVATE\_DATE> 

<PAR\_ID></PAR\_ID> 

<FULL\_AMOUNT>3</FULL\_AMOUNT> 

<CAR\_NUMBER>BBB123</ CAR\_NUMBER > 

<WAYBILL\_NUMBER>0000000003</WAYBILL\_NUMBER> 

<CLOSE\_DATE>2012-02-06</CLOSE\_DATE> 

<S\_USER\_ID>0</S\_USER\_ID> 



<BEGIN\_DATE>2012-02-06</BEGIN\_DATE> 

<WAYBILL\_COMMENT>კომენტარი</ WAYBILL\_COMMENT > 

<BUYER\_STt>0</ BUYER\_STt> 

< is\_confirmed>-1</ is\_confirmed> 

</WAYBILL> 

</WAYBILL\_LIST> 



სადაც: Id - ზედნადების Id 

type - ზედნადების ტიპი 

create\_date - შექმნის თარიღი 

buyer\_tin - მყიდველის პ/ნ ან ს/ნ 

buyer\_name- მყიდველის დასახელება 

start\_address - ტრანსპორტირების დაწყების ადგილი 

end\_address - ტრანსპორტირების დასრულების ადგილი 

driver\_tin - მძღოლის პირადი ნომერი 

transport\_coast - ტრანსპორტირების ღირებულება 

reception\_info - მიმწოდებლის ინფრომაცია 

receiver\_info - მიმღების ინფორმაცია 

26 





delivery\_date - მიწოდების თარიღი 

status - ზედნადების სტატუსი 

activate\_date - გააქტიურების თარიღი 

par\_id - ძირითადის id 

full\_amount - მთლიანი თანხა 

car\_number - მანქანის ნომერი 

waybill\_number - ზედნადების ნომერი 

close\_date - დასრულების თარიღი 

s\_user\_id - სერვისის მომხმარებლის ID 

begin\_date - ტრანსპორტირების დაწყების თარიღი 

waybill\_comment - კომენტარი 

buyer\_st – \(0\) სტატუსის გარეშე \(1\) მიკრო ბიზნესის სტატუსი; \(2\) მცირე ბიზნესის 

სტატუსი; 





7. მყიდველის მიერ მიღებული ზედნადებების სია პარამეტრების ფილტრით 

\(მყიდველის მხარე\) 

public XmlNode get\_buyer\_waybills \_ex \(string su, string sp, string itypes, string seller\_tin, string statuses, 

string car\_number, 

DateTime? begin\_date\_s, 

DateTime? begin\_date\_e, 

DateTime? 

create\_date\_s, 

DateTime? 

create\_date\_e, string driver\_tin, 

DateTime? delivery\_date\_s, 

DateTime? delivery\_date\_e, 

decimal? full\_amount, string 

waybill\_number, 

DateTime? close\_date\_s, 

DateTime? 

close\_date\_e, 

string 

27 





s\_user\_ids, 

string comment, 

int is\_confirmed\) 





გადაეცემა: 

su - სერვისის მომხმარებელი; sp 

- სერვისის პაროლი; 

itypes - ზედნადების ტიპი ები გამოყოფილი „ ,“ით 

seller\_tin - გამყიდველის პირადი ნომერი ან საიდენტიფიკაციო კოდი 

statuses - სტატუსები გამოყოფილი „ ,“ით 

car\_number - მანქანის ნომერი 

begin\_date\_s - დაწყების თარიღი შუალედის დასაწყისი 

begin\_date\_e - დაწყების თარიღი შუალედის დასასრული 

create\_date\_s - შექმნის თარიღი შუალედის დასაწყისი 

create\_date\_e - შექმნის თარიღი შუალედის დასასრული 

driver\_tin - მძღოლის პირადი ნომერი ან სადიენფიკაციო ნომერი 

delivery\_date\_s - მიტანის თარიღი შუალედის დასაწყისი 

delivery\_date\_e - მიტანის თარიღი შუალედის დასასრული 

full\_amount - მთლიანი თანხა 

waybill\_number - ზედნადების ნომერი 

close\_date\_s - დახურვის თარიღი შუალედის დასაწყისი 

close\_date\_e - დახურვის თარიღი შუალედის დასასრული 

s\_user\_id - სერვისის მომხმარებლის id-ები გამოყოფილი ‘,’-ით 

is\_confirmed – 0-დაუდასტურებლები; 1-დადასტურებულები; - 1 

უარყოფილები 



აბრუნებს: 

შემდეგი სახის xml-ს 

<WAYBILL\_LIST> 

<WAYBILL> 

<ID>1668</ID> 

<TYPE>1</TYPE> 

<CREATE\_DATE>2012-02-06</CREATE\_DATE> 28 





<BUYER\_NAME>გიორგი გიორგაძე</ BUYER\_NAME > 

<SELLER\_NAME>ირაკლი ასათიანი</ SELLER\_NAME > 

<SELLER\_TIN>12345678910</ SELLER\_ TIN > 

<START\_ADDRESS>თბილისი, საბურთალოს ქუჩა</START\_ADDRESS> 

<END\_ADDRESS>თბილისი, ნუცუბიძის ქუჩა</END\_ADDRESS> 

<DRIVER\_TIN>11223344551</ DRIVER\_TIN > 

<TRANSPORT\_COAST>0</TRANSPORT\_COAST> 

<RECEPTION\_INFO>ინფორმაცია</RECEPTION\_INFO> 

<RECEIVER\_INFO>ინფორმაცია</ RECEIVER\_INFO > 

<DELIVERY\_DATE>2012-02-06</ DELIVERY\_DATE > 

<STATUS>0</STATUS> 

<ACTIVATE\_DATE>2012-02-06</ACTIVATE\_DATE> 

<PAR\_ID></PAR\_ID> 

<FULL\_AMOUNT>3</FULL\_AMOUNT> 

<CAR\_NUMBER>BBB123</ CAR\_NUMBER > 

<WAYBILL\_NUMBER>0000000003</WAYBILL\_NUMBER> 

<CLOSE\_DATE>2012-02-06</CLOSE\_DATE> 

<S\_USER\_ID>0</S\_USER\_ID> 

<BEGIN\_DATE>2012-02-06</BEGIN\_DATE> 

<WAYBILL\_COMMENT>კომენტარი</ WAYBILL\_COMMENT > 

<SELLER\_ST>0</ SELLER\_ST > 

<IS\_CONFIRMED>-1</ IS\_CONFIRMED > 

</WAYBILL> 

</WAYBILL\_LIST> 



სადაც: Id - ზედნადების Id 

type - ზედნადების ტიპი 

create\_date - შექმნის თარიღი 

buyer\_tin - მყიდველის პ/ნ ან ს/ნ 

buyer\_name - მყიდველის დასახელება 

seller\_tin – გამყიდველის კოდი 

seller\_name -გამყიდველის დასახელება 

start\_address - ტრანსპორტირების დაწყების ადგილი 

end\_address - ტრანსპორტირების დასრულების ადგილი 

driver\_tin - მძღოლის პირადი ნომერი 

transport\_coast 

- 

ტრანსპორტირების 

ღირებულება 

reception\_info - მიმწოდებლის ინფორმაცია 

29 





receiver\_info - მიმღების ინფორმაცია 

delivery\_date - მიწოდების თარიღი 

status - ზედნადების სტატუსი 

activate\_date - გააქტიურების თარიღი 

par\_id - ძირითადის id 

full\_amount - მთლიანი თანხა 

car\_number - მანქანის ნომერი 

waybill\_number - ზედნადების ნომერი 

close\_date - დასრულების თარიღი 

s\_user\_id - სერვისის მომხმარებლის ID 

begin\_date - ტრანსპორტირების დაწყების თარიღი 

seller\_st – \(0\) სტატუსის გარეშე \(1\) მიკრო ბიზნესის სტატუსი; \(2\) მცირე ბიზნესის 

სტატუსი; 





8. 

ზედნადებების სია პარამეტრების ფილტრით 

public XmlNode get\_waybills\_v1\(string su, string sp, string? buyer\_tin, DateTime last\_update\_date\_s, DateTime last\_update\_date\_e\) გადაეცემა: 

su - სერვისის მომხმარებელი; 

sp - სერვისის პაროლი; 

buyer\_tin - მომხმარებლის საიდენტიფიკაციო ნომერი 

last\_update\_date\_s - ბოლო განახლების თარიღი \(დიაპაზონის დასაწყისი\) მაგ: 2024-10-07T12:08:47 

last\_update\_date\_e - ბოლო განახლების თარიღი \(დიაპაზონის დასასრული\) მაგ: 2024-10-07T14:34:49 

აბრუნებს: 



ზედნდებების სიას ფილტრით მითითებულ დროის ჭრილში. 

დაბრუნდება ის ზედნადებები, რომელიც ვებზე მოდის როგროც მიღებულ ისე გაცემულ 

ტაბებში, ავტორიზებული მომხმარებელი იქნება როგორც buyer\_tin ასევე seller\_tin ანუ წამოვა მის მიერ შესყიდული და მის მიერ გაყიდული ზედნადებები კონკრეტულ 

კომპანიასთან. 



შეზღუდვები: 



დროის მაქსიმალური დიაპაზონი 3 დღე 





9. 

ზედნადების აქტივაცია 

public string send\_waybill\(string su, string sp, int waybill\_id\) გადაეცემა: su - სერვისის მომხმარებელი ; 

30 





sp - სერვისის მომხმარებლის პაროლი; 

waybill\_id - ზედნადების ID 



აბრუნებს: ზედნადების ნომერს 





10. ზედნადების დადასტურება 

public bool confirm\_waybill \(string su, string sp, int waybill\_id\) გადაეცემა: su - სერვისის მომხმარებელი ; 

sp - სერვისის 

მომხმარებლის 

პაროლი; 

waybill\_id - ზედნადების ID 

აბრუნებს: 

true თუ დადასტურდა 

False თუ არ დადასტურდა 



11. ზედნადების აქტივაცია აქტივაციის \(ტრანსპორტირების დაწყების\) თარიღის მითითებით 

public string send\_waybill\_vd \(string su, string sp, DateTime begin\_date, int waybill\_id\) გადაეცემა: 

su - სერვისის მომხმარებელი ; 

sp - სერვისის პაროლი; 

begin\_date 

-ტრანსპორტირების 

დაწყების 

თარიღი; 

waybill\_id - ზედნადების ID 

აბრუნებს: 

ზედნადების ნომერს 





12. ზედნადების დასრულება 



public int close\_waybill\(string su, string sp, int waybill\_id\) გადაეცემა: su - სერვისის მომხმარებელი ; 

sp - სერვისის მომხმარებლის პაროლი; 

waybill\_id - ზედნადების ID 

31 





აბრუნებს: 

1-დაიხურა; -1 არა; -101 სხვისი ზედნადებია და ვერ დახურავთ; -100 სერვისის 

მომხმარებლი ან მომხმარებლის პაროლი არასწორია. 



13. ზედნადების დასრულება მიწოდების თარიღის მითითებით 

public int close\_waybill\_vd \(string su, string sp,DateTime delivery\_date ,int waybill\_id\) გადაეცემა: 

su - სერვისის მომხმარებელი ; 

sp - სერვისის მომხმარებლის პაროლი; 

delivery\_date – მიწოდების თარიღი; 

waybill\_id - ზედნადების ID 

აბრუნებს: 

1-დაიხურა; -1 არა; -101 სხვისი ზედნადებია და ვერ დახურავთ; -100 სერვისის 

მომხმარებლეი ან პაროლი არასწორია. 



14. ზედნადების წაშლა 

public int del\_waybill\(string su, string sp, int waybill\_id\) გადაეცემა: 

su - სერვისის მომხმარებელი ; 

sp 

- 

სერვისის 

პაროლი; 

waybill\_id - ზედნადების ID 

აბრუნებს: 

1-დასრულებულია; -1 არა; -101 სხვისი ზედნადებია და ვერ წაშლით -100 

სერვისის მომხმარებელი ან მომხმარებლის პაროლი არასწორია 



15. ზედნადების გაუქმება 

public int ref\_waybill \(string su, string sp, int waybill\_id\) გადაეცემა: su - სერვისის მომხმარებელი ; 

sp - სერვისის მომხმარებლის პაროლი; 

waybill\_id - ზედნადების ID 



აბრუნებს: 

32 





1-დასრულებულია; -1 არა; -101 სხვისი ზედნადებია და ვერ 

წაშლით -100 სერვისის მომხმარებელი ან მომხმარებლის 

პაროლი არასწორია 



ზედნადების აქტივაცია გადამზიდავი კომპანიით ტრანსპორტირებისას 





1. 

გადამზიდველის მიერ სასაქონლო ზედნადების შენახვა 

int save\_waybill\_transporter\(string su, string sp, int waybill\_id, string car\_number, string driver\_tin, int chek\_driver\_tin, string driver\_name, int trans\_id, string trans\_txt, string reception\_info, string receiver\_info\) გადაეცემა string su, string sp სერვისის მომხმარებელი და 

მომხმარებლის პაროლი სადაც: 

waybill\_id ზედნადების ID 



car\_number მანქანის ნომერი driver\_tin მძღოლის 

პირადი 

ნომერი 

chek\_driver\_tin მძღოლის მოქალაქეობა 

driver\_name მძღოლის სახელი 

trans\_id ტრანსპორტირების ტიპის id 



trans\_txt ტრანსპორტირების ტიპის დასხელება 

reception\_info- მიმწოდებლის ინფორმაცია 

receiver\_inf-მიმღების ინფორმაცია 



2. 

სასაქონლო ზედნადების გადაგზავნა 





int send\_waybill\_transporter\(string su, string sp, int waybill\_id, DateTime begin\_date, out string waybill\_number\) 



გადაეცემა 

33 





string su, string sp სერვისის მომხმარებელი და მომხმარებლის პაროლი სადაც: waybill\_id ზედნადების id 

begin\_date ტრანსპორტირების დაწყების თარიღი waybill\_number ზედნადების ნომერი 



3. 

ზედნადების უარყოფა მყიდველისგან 

Bool reject\_waybill\(string su, string sp, int waybill\_id\) 4. 

ზედნადების დასრულება 



int close\_waybill\_transporter\(string su, string sp, int waybill\_id, string reception\_info, string receiver\_info, DateTime delivery\_date\) გადაეცემა 



string su, string sp სერვისის მომხმარებელი და მომხმარებლის პაროლი სადაც: waybill\_id ზედნადების id 

reception\_info- მიმწოდებლის ინფორმაცია 

receiver\_inf- 

მიმღების 

ინფორმაცია 

delivery\_date მიწოდების თარიღი 

XmlNode save\_waybill\(string su, string sp, XmlNode waybill\) Waybill – Xml ში 

ტეგი TRANSPORTER\_TIN გადამზიდავი კომპანიის საიდენტიფიკაციო კოდი 





სერვისი ელ. ზედნადებიდან ელ. ანგარიშ/ფაქტურის წარმოების მეთოდი - 

ანგარიშფაქტურის გამოწერა 



1. ანგარიშ ფაქტურის გამოწერა ზედნადებზე 

public int save\_invoice\(string su, string sp, int waybill\_id, int in\_inv\_id, out int out\_inv\_id\) გადაეცემა: 

su - სერვისის მომხმარებელი ; 

34 





sp 

- 

სერვისის 

პაროლი; 

waybill\_id - ზედნადების ID; 

in\_inv\_id ფაქტურის ნომერი ან 0 თუ ახალია 





აბრუნებს: 

out\_inv\_id - ფაქტურის ნომერი და 1-ფაქტურა შეიქმნა; -1 არა;-101 სხვისი 

ზედნადებზე და ვერ გამოწერთ; -100 სერვისის მომხმარებელი ან პაროლი 

არასწორია 

ზედნადების შაბლონები \(გამოიყება მხლოდ პორტალზე მუშაობისთვის\) 1. ზედნადების შაბლონის შენახვა 

public int save\_waybill\_tamplate\(string su, string sp, string v\_name, XmlNode waybill\) გადაეცემა: 

su - სერვისის მომხმარებელი; sp - 

სერვისის მომხმარებლის პაროლი; 

v\_name- შაბლონის სახელი; 

waybill - შაბლონი იგივე XML-ი როგორიც save\_waybill გადაეცემა 





აბრუნებს: 

1-შეინახა; -1 არა;-100 სერვისის მომხმარებელი ან მომხმარებლის პაროლი 

არასწორია 





2. 

შენახული შაბლონების სიის გამოტანა 

public int get\_waybill\_tamplates\(string su, string sp, out XmlNode waybill\_tamplates\) გადაეცემა: 

su - სერვისის მომხმარებელი ; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: 

waybill\_tamplates XML ს სადაც, არის შაბლონების სახელები და ID-ები 

35 





1-ოპერაცია შესრულდა; -1 არა;-100 სერვისის მომხმარებელი ან 

მომხმარებლის პაროლი არასწორია 



3. 

შაბლონის გამოტანა 

public int get\_waybill\_tamplate\(string su, string sp, int id, out XmlNode waybill\_tamplate\) 

გადაეცემა: 

su - სერვისის მომხმარებელი ; sp - 

სერვისის მომხმარებლის პაროლი; id - 

შაბლონის ID 



აბრუნებს: 

waybill\_tamplate იგივენაირ XML-ს რაც save\_waybill გადაეცემა 

1-ოპერაცია შესრულდა; -1 არა;-100 სერვისის მომხმარებელი ან 

მომხმარებლის პაროლი არასწორია 



4. 

შაბლონის წაშლა 

public int delete\_waybill\_tamplate\(string su, string sp, int id\) გადაეცემა: su - სერვისის მომხმარებელი ; sp - 

სერვისის მომხმარებლის პაროლი; id 

- შაბლონის ID 



აბრუნებს: 

1-ოპერაცია შესრულდა; -1 არა;-100 სერვისის მომხმარებელი ან მომხმარებლის 

პაროლი არასწორია 



პირადი ცნობარების წარმოების მეთოდი 





სასაქონლო კოდების აღრიცხვა \(შტრიხკოდების ბაზა\) \(გამოიყება მხლოლოდ 

პორტალზე მუშაობისთვის\) 



1. შტრიხკოდის შენახვა 

public int save\_bar\_code\(string su, string sp, string bar\_code, string goods\_name, int 36 





unit\_id, string unit\_txt, int a\_id\) 

გადაეცემა: 

su - სერვისის მომხმარებელი; 

sp - სერვისის მომხმარებლის პაროლი; bar\_code – სასაქონლო კოდი - შტრიხკოდი 

goods\_name- საქონლის სახელი 

unit\_id- ერთეულის ID 

unit\_txt-ერთეული 

a\_id - აქციზის ID 



აბრუნებს: 

1-ოპერაცია შესრულდა; 

-1 არა; 

-100 სერვისის მომხმარებელი ან მომხმარებლის პაროლი არასწორია 



2. 

შტრიხკოდის წაშლა 

public int delete\_bar\_code\(string su, string sp, string bar\_code\) გადაეცემა: su - სერვისის მომხმარებელი ; 

sp - სერვისის 

მომხმარებლის 

პაროლი; 

bar\_code – შტრიხკოდი 



აბრუნებს: 

1-ოპერაცია შესრულდა; 

-1 არა; 

-100 სერვისის მომხმარებელი ან მომხმარებლის პაროლი არასწორია 





3. შტრიხკოდების სიის გამოტანა 

public int get\_bar\_codes\(string su, string sp, string bar\_code, out XmlNode bar\_codes\) გადაეცემა: 

su - სერვისის მომხმარებელი; 

37 





sp 

- 

სერვისის 

მომხმარებლის 

პაროლი; 

bar\_code – შტრიხკოდი 



აბრუნებს: 

1-ოპერაცია შესრულდა; 

-1 არა; 

-100 სერვისის მომხმარებელი ან მომხმარებლის პაროლი არასწორია 

bar\_codes- xml-ი სადაც, წერია 

bar\_code – შტრიხკოდი 

goods\_name-საქონლის სახელი 

unit\_id- ერთეულის ID 

unit\_txt-ერთეული 

a\_id- აქციზის ID 



დისტრიბუციისათვის განკუთვნილი ავტომობილების აღრიცხვის მითოდი 





1. მანქანის ნომრის შენახვა 

public int save\_car\_numbers\(string su, string sp, string car\_number\) გადაეცემა: su - სერვისის მომხმარებელი; 

sp - სერვისის მომხმარებლის პაროლი; 

car\_number – მანქანის ნომერი 



აბრუნებს: 

1-ოპერაცია შესრულდა; 

-1 არა; 

-100 სერვისის მომხმარებელი ან მომხმარებლის პაროლი არასწორია 





38 





2. მანქანის ნომრის წაშლა 



public int delete\_car\_numbers\(string su, string sp, string car\_number\) გადაეცემა: 

su 

- 

სერვისის მომხმარებელი 

; 

sp - სერვისის მომხმარებლის პაროლი; 

car\_number – მანქანის ნომერი 



აბრუნებს: 

1-ოპერაცია შესრულდა; 

-1 არა; 

-100 სერვისის მომხმარებელი ან მომხმარებლის პაროლი არასწორია 



3. მანქანის ნომრების სიის გამოტანა 





public int get\_car\_numbers\(string su, string sp, XmlNode car\_numbers\) გადაეცემა: su - სერვისის მომხმარებელი ; sp - 

სერვისის მომხმარებლის პაროლი; 





აბრუნებს: 

car\_numbers xml-ს სადაც, არის მანქანის ნომრები 

1-ოპერაცია შესრულდა; 

-1 

არა; 

-100 

სერვისის 

მომხმარებელი 

ან მომხმარებლის 

პაროლი არასწორია 



დამხმარე ფუქციები 





1. საიდენტიფიკაციო კოდით ან პირადი ნომრით სახელის გამოტანა public string get\_name\_from\_tin\(string su, string sp, string tin\) 39 





გადაეცემა: 

su - სერვისის მომხმარებელი ; 

sp - სერვისის მომხმარებლის პაროლი; 

tin -გადამხდელის საიდენტიფიკაციო ნომერი ან პირადი ნომერი 





აბრუნებს: 

მყიდველის სახელს 





2. შეცდომების კოდები 





public XmlNode get\_error\_codes \(string su, string sp\) გადაეცემა: su - სერვისის მომხმარებელი; 

sp - სერვისის მომხმარებლის პაროლი; 





აბრუნებს: 

შემდეგი სახის Xml-ს 

<WAYBILL\_TYPES> 

<WAYBILL\_TYPE> 

<ID>-1000</ID> 

<TEXT>ტექსტი</ TEXT > 

<TYPE>1</ TYPE > 

</WAYBILL\_TYPE> 

</WAYBILL\_TYPES> 



სადაც, ID – შეცდომის კოდი ID; 

TEXT - შეცდომის დასახელება; 

TYPE – 1 ძირითადი ზედნადების, 2 საქონლის ჩანაწერების, 3 

ანგარიშ ფაქტურის გამოწერის შეცდომები. 

40



