# Användningsfall och behörigheter

| Användningsfall | Client | Admin |
| --- | --- | --- |
| Skicka ett webbönskemål | För det egna bolaget | |
| Läsa listan, detaljerna och veckoplanen | Det egna bolaget | Alla bolag |
| Läsa och skriva kommentarer | På det egna bolagets önskemål | På alla bolags önskemål |
| Ange prioritet, planera vecka och byta status | | För alla bolag enligt domänens statusregler |

Vid inlämning hämtar backend organisation och avsändare från den inloggade användaren. Vid läsning och ändring kontrollerar backend både rollen och åtkomsten till det aktuella önskemålet. Samma kontroll gäller när klienten anger ett känt uppgifts-id eller kommenterar direkt via API:t. Oinloggade saknar åtkomst till kunduppgifter.
