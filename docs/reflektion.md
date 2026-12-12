#Reflektion – Kappahl

##Vad gick bra?

Jag är mest nöjd med hur jag lyckades gå från kundens beskrivning av arbetet i butiken till ett konkret flöde för att ta emot plagg. Det jag tyckte var roligast var att först skissa på papper, sedan prova idéerna i en klickbar prototyp och till sist se hur de fungerade i appen. När jag själv gick igenom en inlämning blev det tydligt vilka uppgifter personalen behöver se i varje steg.

På den publicerade appen testade jag själv alla tre rollerna. Som Amira registrerade jag ett plagg med prisförslaget 70 kr och fick plaggnumret P1012. Jag markerade sedan samma plagg som sålt och öppnade historiken. Jag såg också ett plagg med statusen ”Till återvinning”. Det jag uppskattade mest var att jag kunde följa vad som hade hänt med ett specifikt plagg även efter att det bytt status.

Som samordnaren Kim ändrade jag grundpriset för kategorin Body till 35 kr. Under ”Senast ändrat av” stod det sedan ”Kim Lind, 2026-12-12”. Det fick mig att se värdet av att visa vem som gjort en ändring. Om någon i butiken undrar varför ett prisförslag har ändrats vet personalen vem de kan fråga.

Som administratören Ahmed skapade jag kontot hager och butiken Borås. Jag såg också markeringen ”Du” på min egen rad. Det är en liten detalj som gör det lättare att skilja det egna kontot från de konton man administrerar.

Alla 60 automatiska tester gick igenom. De omfattade bland annat inloggning och utloggning, flera plagg på samma inlämning, prisjusteringar, sökning, statusfilter, försäljning, historik, grundpriser, butiksöversikt och administration av konton och butiker. Jag är särskilt nöjd med att testerna även täckte missbruksberättelserna MB-1 till MB-6. Det gav mig ett sätt att kontrollera att varje roll bara kommer åt sina egna funktioner.

##Vad var svårt?

Jag fastnade flera gånger i felsökningen. Några filer hamnade i fel mapp och ett filnamn blev felstavat. Vid ett annat tillfälle var filer låsta eftersom API:t fortfarande kördes i en annan terminal. Det lärde mig att läsa felmeddelandet noggrant och kontrollera filnamn, sökvägar och vilka processer som körs innan jag börjar ändra i koden.

Jag behövde också gå tillbaka till planeringen. Efter Nemanjas återkoppling på Del A uppdaterade jag den tekniska planen och förtydligade UC-5. Det fick mig att inse hur lätt det är att något som känns självklart när jag själv har ritat en vy blir otydligt för den som bara läser beskrivningen av flödet.

När jag granskade historiken på den publicerade appen såg jag att klockslaget låg en timme efter svensk tid. Historiken visade UTC och jag testade i december, när Sverige har vintertid. För en medarbetare som precis har markerat ett plagg som sålt kan det se ut som om försäljningen skedde en timme tidigare. Den detaljen hade jag lätt kunnat missa om jag bara hade kontrollerat att händelsen fanns i historiken.

##Vad har jag lärt mig?

Jag har blivit bättre på att omvandla ett kundsvar till ett krav som går att testa. En user story beskriver vad användaren behöver kunna göra och varför. När jag sedan skriver acceptanskriterier i formen Givet, När och Så behöver jag bestämma exakt vilket resultat användaren ska få. Det är ofta då jag upptäcker vilka frågor jag fortfarande har om gränser och undantag.

Jag förstår också bättre varför det är bra att arbeta med en separat branch och en pull request per story. Då kan jag jämföra en avgränsad ändring med acceptanskriterierna i rätt issue. Om ett test misslyckas har jag färre ändringar att gå igenom. Genom att koppla pull requesten till rätt issue med exempelvis Closes #12 går det dessutom att följa arbetet från planering till färdig kod.

En viktig lärdom om säkerhet var skillnaden mellan att vara inloggad och att ha rätt att utföra en viss handling. En användare kan ha ett giltigt konto och ändå sakna behörighet att registrera ett plagg i en annan butik. Därför behöver API:t kontrollera både användarens roll och vilken butik uppgifterna tillhör. Att dölja en knapp i gränssnittet räcker inte. Bland testerna finns också kontroller av att anrop utan token ger 401 och att inloggningen spärras efter fem misslyckade försök.

Jag har fått en tydligare bild av hur olika typer av tester kompletterar varandra. Med ett enhetstest kan jag kontrollera en avgränsad regel, som hur plaggets skick påverkar prisförslaget. Med ett integrationstest kan jag kontrollera hur API:t svarar när en användare försöker göra något som rollen saknar behörighet till. När jag själv provar appen i webbläsaren kan jag dessutom bedöma om det är tydligt för användaren vad som hände.

Jag fick också se hur CI och CD fungerar i mitt projekt. GitHub Actions bygger och testar koden vid varje pull request. Den gröna bocken visar att de automatiska kontrollerna har gått igenom. När jag sedan slår ihop ändringen med main publicerar Render automatiskt en ny version. Genom att själv prova den publicerade versionen kunde jag även upptäcka sådant som testerna inte fångade upp, till exempel hur tiden visades i historiken.

På Renders gratisplan märkte jag att appen går i vila när den inte används. I min nuvarande lösning återställs dessutom databasen vid omstart. För en butik har de två problemen olika konsekvenser. En långsam start gör att personalen får vänta, medan en återställd databas kan innebära att registrerade plagg och deras historik försvinner. Det förändrade hur jag skulle prioritera nästa version.

##Hur använde jag kundens svar?

Nemanjas beskrivning av en kund som kommer in med en hel påse plagg förändrade hur jag tänkte kring registreringen. Jag hade först fokus på vad som behövdes för att registrera ett plagg. När jag tänkte på hur personalen skulle göra samma sak flera gånger i rad blev det minst lika viktigt vad som händer direkt efter att ett plagg har sparats.

Därför valde jag att ha knappen ”Spara och registrera nästa”. Personalen kan fortsätta direkt med nästa plagg utan att gå tillbaka till startsidan. Samtidigt behöver de hinna skriva av plaggnumret för hand. Jag valde därför att visa numret tydligt efter registreringen. Här behövde jag väga snabbhet mot risken att fel nummer hamnar på ett plagg. Utan kundens förklaring hade jag troligen nöjt mig med en kort bekräftelse på att plagget hade sparats.

Samma situation påverkade valet av tre stora knappar för skick A, B och C. De tar mer plats än en rullista, men personalen ser alla alternativ direkt och kan välja med ett tryck. Eftersom valet upprepas för varje plagg bedömde jag att det var värt utrymmet.

Ett annat viktigt svar gällde hur mycket personalen får justera priset. Gränsen på ±20 % gav mig en tydlig regel att utgå från. Med prisförslaget 70 kr motsvarar det en justering på högst 14 kr åt vardera hållet, alltså ett intervall från 56 till 84 kr. Jag valde också att visa hur prisförslaget räknas fram så att personalen kan förklara priset om kunden frågar. I de automatiska testerna kontrollerade jag justeringar inom intervallet, över och under gränserna samt vad som händer när en motivering saknas.

##Vad skulle jag göra annorlunda?

Om jag började om i morgon skulle jag tidigare under Del B bygga ett litet men komplett flöde där jag kan logga in, registrera ett plagg och se det i listan. Jag skulle koppla ihop gränssnittet, API:t och databasen direkt och sedan prova samma flöde på Render. Då skulle jag få mer tid att upptäcka skillnader mellan den lokala och den publicerade versionen.

Min första prioritering i nästa version skulle vara att se till att uppgifterna finns kvar efter en omstart. Jag skulle använda en databas med beständig lagring och lägga till ett konkret test i en testmiljö. Jag skulle registrera ett plagg, markera det som sålt, starta om tjänsten och kontrollera att plaggnumret, statusen och historiken fortfarande finns kvar. För mig är det viktigare än att lägga till fler funktioner, eftersom personalen måste kunna lita på tidigare registreringar.

Jag skulle också behålla UTC för lagringen av tidpunkter och låta gränssnittet visa svensk lokal tid. Jag skulle testa med datum under både sommar- och vintertid så att visningen blir rätt året runt.

I nästa version skulle jag vilja undersöka om knappen ”Spara och registrera nästa” faktiskt gör arbetet snabbare. Jag skulle låta testpersoner registrera fem plagg i följd, ta tid och kontrollera att varje handskrivet nummer hamnar på rätt plagg. Sedan skulle jag jämföra med ett flöde där man går tillbaka till listan mellan varje registrering. Om det går snabbare men fler nummer blir fel skulle jag se över hur bekräftelsen visas innan jag försöker minska antalet klick ytterligare.

##Hur använde jag AI? 

Jag använde AI som stöd för att strukturera dokumentationen, formulera mina designmotiveringar och sammanställa den här reflektionen utifrån mina anteckningar och testresultat. Jag skrev själv kundfrågorna och använde Nemanjas svar för att uppdatera mina use cases och user stories. När jag granskade företagsbeskrivningen jämförde jag uppgifterna med källorna och tog bort påståenden som inte stämde. Jag kontrollerade också lösningen genom att gå igenom prototypen och prova alla tre rollerna i den publicerade appen.

##Mer detaljer finns i docs/ai-logg.md. 