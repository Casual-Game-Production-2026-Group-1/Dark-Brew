VAR player_score = 0
(You) Hi, Welcome to Dark Brew.
* What can I get you today Than?
-
(Than) I will have a medium roast, light brew.
(Than) With caramel, salt, sugar, nut milk and ice.
* Sounds good, it'll be ready soon.
-
(Than) Thank you mortal.
* How is your day?
-
(Than) Good. I'm back to work.

* That sounds nice, back to habit.
~ player_score += 1
-> Than4_1
* I bet its boring now.
~ player_score -= 1
-> Than4_2
* Anything feel different?
-> Than4_3


=== Than4_1 ===
(Than) Yes, it is nice.
(Than) I am more relaxed.
* That's good.
-> Than5
-> END

=== Than4_2 ===
(Than) Are you calling my work boring?
* Only a little.
-
(Than) I guess so.
(Than) May I have my drink?
* Here it is.
-> END

=== Than4_3 ===
(Than) I am more relaxed.
* That's a good thing.
-> Than5
-> END


=== Than5 ===
(Than) I must go back to work.
* Oh okay, here is your drink.
-
(Than) Thank you, have a nice day.
* You as well Than.
-> END











