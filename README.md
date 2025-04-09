# Refactring 
TODO: Give a short introduction of your project. Let this section explain the objectives or the motivation behind this project. 
In dit project wordt de code van 2 bestaande applicaties geanalyseerd en opnieuw gestructureerd om zo te komen tot een nieuw project. 
De ontwerpers  kozen als naam van hun applicaties enerzijds SYNTAX ERROR en anderzijds NOAHS ARK. 
We verwijzen naar deze projecten als SYNTAX respectievelijk NOAH. 

# Doel van de bestaande applicaties SYNTAX en NOAH 
Het doel van de applicaties was om een web gebaseerde applicatie te bouwen die helpt met het beheren van voedsel in voorraad
en het bepalen van wat met deze voorraad aan gerechten is te realiseren. 
De applicatie laat toe om een gerecht oor te stellen op basis van de producten in voorraad die de houdbaarheidsdatum naderen.
Een gedetailleerde beschrijving is te vinden in het document 'Voedselvoorraad beheer'.

# Analyse en strategie

    
## Prioritaire code
Backend: Syntax  
Frontend: Noah 
Zo veel mogelijk code overnemen. 

Bij Noah en Syntax de models / dto’s gebruiken en in in de request de properties aan elkaar mappen. 

##Meer technisch 

De mapping gebeurt in de backend  

Op basis van een datatransformatie 

En daarvoor een aparte servicelayergebruiker 

De endpoints in Syntax worden aangepast voor het gebruik in Noah 

Vragen
Kunnen frontend / backend alle2 in javascript? 
Wat is de reden voor dotnet in backend? 

## Repository? 

Gebruik maken van Azure voor DevOps. 

Starten vanuit repos en blijven pushen 

Een branch voor elke nieuwe feature; veel features gebruiken. 

## Opslag 

Het valt sterk te overwegen om ook de opslagmogelijkheden van Azure te gebruiken, cocreet SQL. 

Het zou goed zijn aan te vullen met Microsoft Identity om inloggen en authorisatie mogelijk te maken. 

Meer gedetailleerd in het document Procesbeschrijving NT.docx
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