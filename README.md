# Pinball

A project developed over the course of a month to explore concepts such as rapid prototyping, quick iterations, and Unitys 3D physics system to create as complete of a prototype in as little time as possible.

### Implementation
The pinball machine is driven via a very simple *Event Bus* that controls the state of the game. The ball is typically the one who sends out the main signals accoring to what it has collided with, or what area it has entered.

### Black Hole Feature
At the top of the play area lies a black hole sphere in which that ball can get caught. The black hole functions in a way that the closer the ball is to the center the more force there is applied. The balls force increases exponentially until it reaches a certain threshold, the point of no return. When reaching the point of no return, the ball is immediately stopped (to prevent unnatural behavior) and then a smaller force is applied to sink the ball towards the center. After that the ball is drained, and all rewards are reset.

