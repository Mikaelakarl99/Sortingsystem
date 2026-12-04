# Sortomatic 9000

## Beskrivning

Detta är ett terminal-program som automatisk sorterar filer och lägger dem i olika mapper baserat på filändelse. Så länge programet körs så kommer alla filer i den bevakade mappen att hanteras, alla fil-typer som vi lagt till, kommer flyttas. Har filen en filändelse som inte finns med i konfiguarionsfilen, kommer den ligga kvar ohanterade i huvudmappen. Programmet bevakar mappen och filerna som läggs till sedan loggas dessa i en separat logg-fil. Det finns alltså en konfigurationsfil med namnet Inställningar.xml och det är där vi skriver in vilka filer som ska till vilken mapp och vilken mapp vi vill bevaka. Det är även i Konfigurationsfilen som vi bestämmer vart log-filerna sparas.

### Intställningar.xml
<img width="458" height="236" alt="Skärmbild 2026-11-03 145836" src="https://github.com/user-attachments/assets/7f369d88-2cd1-4596-9dff-516c5585d5ec" />

## Krav
För att kunna köra programmet behövs:
* Tillgång till Konfigurationsfilen
* Mapparna som anges i Konfigurationsfilen måste finnas
* Mappen där logg-filen ska sparas måste finnas

### Fel meddelande
Om någon av dessa skulle saknas kommer programmet avslutas med felkod och det står tydligt vad som saknas.

## Köra programmet

### Instruktioner

Eftersom detta är ett terminalprogram behöver du öppna terminalen och gå in i rätt projekt-mapp för att kunna köra programmet. 
Använd följande kommando för att komma till rätt mapp: cd Laboration

* Lagerregister - Huvudmapp
   * Laboration fil - Mapp  <= Här vill vi vara.
     *  Program.cs - fil

Se till att Sökvägarna för Mapparna och filtyperna i Inställningar.xml stämmer överens med det filer och mappar du vill använda när programmet körs.

Skriv in kommandot "dotnet run" i terminalen, när programmet körs flytta de filerna du vill sortera in i den bevakade mappen och sedan vänta tills filerna har flyttat över. Använd Ctrl C för att avsluta programmet.

