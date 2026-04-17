using HotelMega.MenuStateMachine.StatePattern;

namespace HotelMega;

public static class Program {
    private static void Main(string[] args) {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        MenuStateContext.CreateInstance().StartContext();
    }
}

//              ---     G - KRAV    ---
//              1: (G) ER diagram ska ha alla entiteter som behövs för att hotellappen ska fungera enligt appens beskrivning. 
//              2: (G) Skapa MS-SQL syntaxer som kan utföra ’Select’, ’Where’, ’Order By’ uppgifter mot din databas.
//
//              ---     VG - KRAV   ---
//              3: (VG) Beskriv i ett dokument vad du har gjort för att garantera att dina tabeller möter 3NF:s krav.
//              4: (VG) Skapa MS-SQL syntaxer som kan utföra ’Joins’, ’Group By’ och minst en ’Subquery’ mot din databas

//              ---     G Tasks     ---
//          •	Det skall gå att registrera ett rum och rummets uppgifter skall kunna ändras.
//          •	Applikationen skall hantera ett antal rum. 
//          •	Ett rum ska kunna vara enkelrum eller dubbelrum.
//          •	För dubbelrum ska det finnas möjlighet till att sätta in extrasängar (1 eller 2 beroende på rummets storlek).
//          •	Det skall gå att registrera en kund och kundens uppgifter skall kunna ändras. 
//          •	Seed minst 4 rum
//          •	Seed minst 4 gäster
//          •	Användaren måste välja datum då rummet ska bokas.
//          •	Ett rum kan bokas av en kund för en eller flera nätter. 
//          •	En bokning ska göras med hjälp av ett datum och kan bokas idag eller någon i framtiden!
//          •	Appen ska inte tillåta bokningar på datum som har redan passerat
//          •	Man ska inte kunna ”checka ut” innan man har ”checkat in”!
//          •	Den skall också se till att det inte går att boka ett rum på ett datum där det redan finns en bokning.

//              ---     VG Tasks     ---
//          •	Applikationen måste kontrollera om det finns bokningar innan den tar bort en kund.
//          •	Applikationen skall hantera bokningar och visa vilka rum som är lediga under en viss period. 
//          •	Det skall gå att avboka ett rum eller ändra en bokning.
//          •   Det skall gå att söka på ett datum eller datumintervall och antal personer och få fram alla lediga rum som motsvarar sökningen.
//          •	Till varje bokning skall det kopplas en betalning dvs en faktura. 
//          •	Applikationen skall kunna registrera en inkommen betalning på en faktura. 
//          •	Om inte en betalning registrerats inom 10 dagar efter att bokningen är gjord annulleras bokningen dvs den upphör att gälla.