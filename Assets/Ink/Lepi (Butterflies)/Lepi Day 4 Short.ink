VAR player_score = 0

(You) Hello Lepi.
* What drink are we choosin today?
-
(Lepi) I'll have a light Roast, light brew.
(Lepi) With almond milk, with cinnamon, nutmeg and ice.
* Perfect. Coming up next.
-
(Lepi) How's your day going?
* Good, how is yours?
-
(Lepi) Good so far, working on class material.

* Nice, sounds like fun.
~ player_score += 1
-> Lepi4_1
* I bet its boring.
~ player_score -= 1
-> Lepi4_1
* Like what?
-> Lepi4_3

=== Lepi4_1 ===
(Lepi) It is.
(Lepi) I'm gonna do a lesson on footwork.
* Cool, hopefully it goes well.
-
(Lepi) I hope so too.
-> Lepi5
-> END

=== Lepi4_2 ===
(Lepi) Boring?
(Lepi) I guess you might be right.
(Lepi) I must go fix it, can I have my drink?
* Sure, here you go.
-> END

=== Lepi4_3 ===
(Lepi) Like the history of dance.
* Sounds very interesting.
-
(Lepi) It will be.
(Lepi) I have a powerpoint all about it.
-> Lepi5
-> END


=== Lepi5 ===
(Lepi) Well I must go finish it.
(Lepi) The next class is tomorrow.
* Here is your drink, have a good day.
-
(Lepi) You too.
-> END






