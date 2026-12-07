VAR player_score = 0

(You) Hey Acro, hows it going?
* What can I get for you today?
-
(Acro) I'll have a light roast, dark brew with ice, nutmeg, chocolate, cinnamon and animal milk, please.
* Coming right up Acro.
-
(Acro) The building is done.

* That's amazing Acro.
~ player_score +=1
-> Acro5_1
* Eh, it's just a building.
~ player_score -=1
-> Acro5_2
* Nice, now I people can get help.
-> Acro5_3

=== Acro5_1 ===
(Acro) Thank you.
(Acro) I will be great to relax.
* I bet you need a break haha.
-> Acro6
-> END

=== Acro5_2 ===
(Acro) I guess your right.
(Acro) May I have my drink?
* Yes, here it is.
-> END

=== Acro5_3 ===
(Acro) Yep.
(Acro) Will be a great thing.
* 100 Percent.
-> Acro6
-> END


=== Acro6 ===
(Acro) I have to go get ready.
(Acro) The ceremony is tonight.
* Good luck Acro. I may come to it.
-
(Acro) Hopefully I see you there.
* Here is your coffee.
-> END














