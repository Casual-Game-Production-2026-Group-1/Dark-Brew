VAR player_score = 0
(You) Hi Ari, welcome back in.
* What would you like?
-
(Ari) I'll have my usual please.
* 1 Espresso, coming right up.
-
* Hows your day?
-
(Ari) Good, working on my book.

* Hows that going?
~ player_score +=1
-> Ari4_1
* Ehh sounds boring.
~ player_score -=1
-> Ari4_2
* Nice.
-> Ari4_3


=== Ari4_1 ===
(Ari) Good so far.
(Ari) I'm halfway done.
* Cool, can't wait to read it.
-> Ari5
-> END

=== Ari4_2 ===
(Ari) Oh ok, can I have my drink please?
* Yes maam, here you go.
-> END

=== Ari4_3 ===
(Ari) I know, its fun to write.
(Ari) Do you like writing?
* Sometimes haha
-> Ari5
-> END



=== Ari5 ===
(Ari) Gotta run and grab the kids.
(Ari) Good luck.
* You too Ari, heres your order.
-> END













