# Datamodell och statusbyten

Beslutslogg för LIA1-5. Webbönskemål är det som kallas uppgift i backloggen.

| Entitet | Obligatoriskt | Valfritt |
| --- | --- | --- |
| Organisation | Id och namn | |
| Användare | Id, inloggningsadress, roll och (för Client) organisation | Organisation för Admin |
| Webbönskemål | Id, organisation, avsändare, beskrivning, status och skapandetid | Sidlänk, prioritet och planerad vecka |
| Kommentar | Id, webbönskemål, författare, text och skapandetid | |

Varje önskemål tillhör exakt ett bolag. En kommentar tillhör samma bolag som sitt önskemål. Beskrivningar och kommentarer måste innehålla text. Planerad vecka anges med både ISO-veckoår och veckonummer. Veckan måste finnas det året. En planering gäller samma önskemål i kundens lista och i veckoplanen.

## Status

Ett nytt önskemål får status **Inkommet**. Tabellen anger alla tillåtna byten för Admin.

| Från | Kan bytas till | Villkor |
| --- | --- | --- |
| Inkommet | Planerat, Inväntar underlag | Planerat kräver en planerad vecka. |
| Planerat | Pågår, Inväntar underlag | |
| Pågår | Klart, Inväntar underlag | |
| Inväntar underlag | Föregående status | Vid paus sparas föregående status. När underlaget kommit in återgår önskemålet till just det steget. Planerad vecka bevaras. |
| Klart | Inga ytterligare statusar | |

När kunden behöver skicka en bild kan Admin pausa önskemålet från Pågår. Kunden kan kommentera. Admin återupptar arbetet och status blir Pågår igen.
