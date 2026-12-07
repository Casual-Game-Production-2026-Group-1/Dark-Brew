VAR player_score = 0
(You) Hi, Welcome to Dark Brew.
* What can I get you today?
-
(Phobo) I'll have a Dark Brew, Dark Roast with Espresso, salt, caramel, chocolate, and ice.
* Perfect, I will get right to it.
-
(Phobo) How is your day?
* Good so far, how is yours?
-
(Phobo) A bit interesting.
(Phobo) I have a promotion interview today.

* You will do great Phobo.
~ player_score += 1
-> Phobo3_1
* Don't freak out during it.
~ player_score -= 1
-> Phobo3_2
* I get the coffee order then haha.
-> Phobo3_3


=== Phobo3_1 ===
(Phobo) Thank you.
(Phobo) I think I will do fine.
* I bet you will
-> Phobo4
-> END

=== Phobo3_2 ===
(Phobo) Do you think I will?
* That's not what I meant.
-
(Phobo) That's okay, can I have my drink?
* Here it is Phobo.
-> END

=== Phobo3_3 ===
(Phobo) Yeah, it will help me get through it.
* Probably, and keep you up tonight haha.
(Phobo) Haha yeah.
-> Phobo4
-> END


=== Phobo4 ===
(Phobo) I must go.
(Phobo) The interview is in an hour.
* Sounds good, heres your order.
-
(Phobo) Thank you, have a nice day.
* You too Phobo, good luck.
-> END


















