VAR player_score = 0
(You) Hi Ari, welcome back in.
* What would you like?
-
(Ari) I'll have my a Medium Roast, dark brew.
(Ari) With cow milk, cinnamon, salt and ice.
* Coming right up.
-
(Ari) I finished my book.

* Congradulations Ari.
~ player_score +=1
-> Ari6_1
* Wow that was fast.
-> Ari6_2
* Oh.... okay
~ player_score -=1
-> Ari6_3


=== Ari6_1 ===
(Ari) Thank you, can't wait to publish it.
* I bet it will be a good read.
-
(Ari) Thanks.
-> Ari7
-> END

=== Ari6_2 ===
(Ari) Yeah, the kids went to sleep fast.
(Ari) Haha
* Haha
-> Ari7
-> END

=== Ari6_3 ===
(Ari) What does that mean?
* Oh nothing.
-
(Ari) Okay then, I gotta go.
* Here is your drink.
-> END



=== Ari7 ===
(Ari) Sorry to cut this short.
(Ari) But I must go see my agent.
* Good luck Ari, heres your pick me up.
-
(Ari) Thank you.
-> END













