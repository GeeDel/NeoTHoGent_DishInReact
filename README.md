# Refactring 

In dit project wordt de code van 2 bestaande applicaties geanalyseerd en opnieuw gestructureerd om zo te komen tot een nieuw project. 
De ontwerpers  kozen als naam van hun applicaties enerzijds SYNTAX ERROR en anderzijds NOAHS ARK. 
We verwijzen naar deze projecten als SYNTAX respectievelijk NOAH. 

# Doel van de bestaande applicaties SYNTAX en NOAH 
Het doel van de applicaties was om een web gebaseerde applicatie te bouwen die helpt met het beheren van voedsel in voorraad
en het bepalen van wat met deze voorraad aan gerechten is te realiseren. 
De applicatie laat toe om een gerecht voor te stellen op basis van de producten in voorraad die de houdbaarheidsdatum naderen.
Een gedetailleerde beschrijving is te vinden in de appendix 'Voedselvoorraad beheer'.

# Analyse en strategie

- routering op orde brengen
- gebruik van de oorspronkelijk endpoints en dto's/models/ classen
bedoeling is om in eerste instantie  te testen met postman
- systematisch aanpassing van de namen

    voedselgroeps => voedselgroepen
    ingredients => ingredienten
    gerechts => gerechten
    voedsels => voedselvoorraad

- systematisch gebruik van Id in de class-en tenzij het anders nodig is

- De mapping gebeurt in de backend. Overwegen om te werken op basis van een datatransformatie. Daarvoor een aparte servicelayer gebruiken?
De endpoints in Syntax worden aangepast aan het gebruik in Noah.

    
## Prioritaire code
Backend: Syntax  
Frontend: Noah 
Zo veel mogelijk code overnemen. 

Bij Noah en Syntax de models / dto’s gebruiken en in in de request de properties aan elkaar mappen. 

##Meer technisch 

## Uitwerking van de API

- maakt gebruik van dotnet9.0
- entities en relation by convention (microsoft entityframework)
seeding met HasData()
database seeden met migration:
dotnet ef migrations add DesignAndSeeding -p VoedselVoorraadbeheer.Persistence -s VoedselVoorraadbeheer.Api
- dto's om cirkelverwijzingen te vermijden
- de repository-acties vangen in een try / cath en een resultDatamodel gebruiken om fouten of gegevens door te geven
de methoden awaiten met async
-  gebruik maken van een resultmodel om fouten en data door te geven aan de aanroepende procedure
- gebruik maken van mysql-server die beschikbaar is op Linux 
Hiervoor gebruik maken van nuGet-package Pomelo.EntityFrameworkCore.MySql wat duidelijk beter is dan MySql.EntityFrameworkCore omdat dit problemen geeft met de 'lock'.

## Uitwerking van Client

- de client is geschreven in javascript React + Vite
- er was aanpassing nodig van de comonent Sidebar.jsx waar het gebruik van NavLink een fout gaf in de node modules. Concreet moest er een aanpassing gebeuren in App.jsx en de SideBar component binnen de Routes te plaatsen.
- er wordt afgezein van een apart layer voor de mapping. De aanpassingen kunnen heel eenvoudig gebeuren binnen de pages  componenten.


# Vragen
Kunnen frontend / backend alle2 in javascript? 
Wat is de reden voor dotnet in backend? 

## Repository? 

Gebruik maken van Azure voor DevOps. 

Starten vanuit repos en blijven pushen 

Een branch voor elke nieuwe feature; veel features gebruiken. 

## Opslag 

Het valt sterk te overwegen om ook de opslagmogelijkheden van Azure te gebruiken, cocreet SQL. 

Het zou goed zijn aan te vullen met Microsoft Identity om inloggen en authorisatie mogelijk te maken. 

### Probleem: request van react naar dotnet en  Duende IdentityServer 
- npm i oidc-react
- npm i oidc-client-ts
- met --force omwille van dependecies
- aanpassingen app.js
import { AuthProvider } from 'oidc-react';

const oidcConfig = {
  onSignIn: () => {
    // Redirect?
  },
  authority: 'https://oidc.io/oauth',
  clientId: 'this-is-a-client-id',
  redirectUri: 'https://my-app.com/',
};

const Routes = () => (

# Opstartgids

TODO: Guide users through getting your code up and running on their own system. In this section you can talk about:
1.	Installation process
2.	Software dependencies
3.	Latest releases
4.	API references

# Build and Test
TODO: Describe and show how to build your code and run the tests. 

# Contribute
TODO: Explain how other users and developers can contribute to make your code better. 

If you want to learn more about creating good readme files then refer the following [guidelines](https://docs.microsoft.com/en-us/azure/devops/repos/git/create-a-readme?view=azure-devops). You can also seek inspiration from the below readme files:
- [ASP.NET Core](https://github.com/aspnet/Home)
- [Visual Studio Code](https://github.com/Microsoft/vscode)
- [Chakra Core](https://github.com/Microsoft/ChakraCore)

#Appendix: Voedselvoorraad beheer (Nimble-it) 

Context 

Voedsel wordt op voorhand aangekocht om in voorraad te zijn voor het moment dat een gerecht op basis van dat voedsel gemaakt wordt.
Dikwijls blijft een deel van dat voedsel ongebruikt.  
Soms blijft er van het gemaakte gerecht wat over en dat moet dan bewaard worden voor een later (her) gebruik. 
Niet elke voedsel in voorraad kan in een bepaald gerecht gebruikt worden en soms is er te weinig van dat voedsel over om een volledige gerecht te realiseren. 
Tenslotte heeft voedsel in voorraad een beperkte houdbaarheid en moet het dus op tijd worden verwerkt en/of verbruikt. 

#Doel van de applicatie 

Het bouwen van een web gebaseerde applicatie die het helpt met het beheren van voedsel in voorraad 
en het bepalen van wat met deze voorraad aan gerechten is te realiseren 


#Data 

Er zijn een aantal tabellen waar allerlei informatie te vinden is 

## Een tabel van gerecht beschrijvingen 

Naam van het gerecht 
Foto van dat gerecht 
Lijst van voedsel dat nodig is voor het aanmaken van dat gerecht 
Voor elke voedsel in de lijst, de hoeveelheid in 100-gram of in aantal die nodig is voor dat voedsel 
Eenheid in de voorraad (aantal of gewicht) 

## Een tabel van voedselgroepen: voorbeelden van voedselgroepen zijn:  

Fruit 
Groenten 
Vlees 
Vis 
Bereide sausen 
Bereide gerechten 

##Een tabel met voor elke voedselgroep subwaarden:  

### Voorbeeld voor Groenten 
Spinazie 
Paprika 
Brocoli 

### Voorbeeld voor Vlees
Kip 
Rundgehakt 
balletjes 

##Een tabel met voedsel in voorraad 

Voedselnaam 
Foto van dat voedsel 
Voedselgroep 
Subvoedselgroep 
Hoeveelheid 
Datum in voorraad 
Houdbaarheidsdatum 

#De toepassing 

Maak een website die toelaat het volgende te realiseren 

        Het uitvoeren van CRUD operaties op alle tabellen 

        Het maken van een user interface die toelaat om de voorraad te ondervragen op basis van de datum va	n wanneer dit voedsel in de voorraad werd opgenomen te sorteren van oudste naar nieuwste 

        Het maken van een user interface die toelaat om de voorraad te ondervragen op basis van de houdbaarheidsdatum van dit voedsel te sorteren van oudste naar nieuwste 

        Het maken van een user interface waar men op basis van een geselecteerd gerecht kan bepalen welke voedselbestanddelen in voorraad zijn en voor elke nodig bestanddeel hoeveel ervan in voorraad is of nog bijgekocht moet worden  

        Het maken van een user interface waar men op basis van een voedselbestanddeel kan selecteren welke gerechten met dit bestanddeel kunnen gemaakt worden en te sorteren op basis van de beschikbaarheid van voedselbestanddelen die beschikbaar zijn. 

        Het maken van een user interface waar men de lijst van gerechten toont die men met de 5 langst in voorraad zijnde voedselonderdelen kan bereiden.  

 

 