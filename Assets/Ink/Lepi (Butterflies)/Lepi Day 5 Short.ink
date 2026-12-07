VAR player_score = 0

(You) Hello Lepi.
* What drink are we choosin today?
-
(Lepi) I'll have a dark Roast, medium brew with Espresso, animal milk, nutmeg, salt, and caramel.
* Perfect. Coming up next.
-
* How's your day.
-
(Lepi) Good, my class went great.
* Nice, whats next?
-
(Lepi) I have another performance.

* I hope it goes well.
~ player_score += 1
-> Lepi5_1
* Hope its better than the last one.
~ player_score -= 1
-> Lepi5_2
* That sounds fun.
-> Lepi5_3

=== Lepi5_1 ===
(Lepi) Me too, there are critics coming.
* Oh my, that sounds like some pressure.
-
(Lepi) A little bit.
(Lepi) But it should be fine.
-> Lepi6
-> END

=== Lepi5_2 ===
(Lepi) Was the last one not good?
* That's not what I mean
-
(Lepi) Can I just have my coffee please.
* Here you are
-> END

=== Lepi5_3 ===
(Lepi) Hopefully.
* You will kill it.
-
(Lepi) Thanks.
-> Lepi6
-> END


=== Lepi6 ===
(Lepi) I have to go practice.
(Lepi) Have a good weekend.
* You too Lepi, here you are.
-> END




