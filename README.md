# CMP6206 ANT WARS

2 rival ant factions fighting each other for survival 3 different types of ants each with a different AI. Worker ants going to collect food will use FSM, Soldier ants protecting the nest will use GOAP and the defending queen will use behaviour trees. This project is a hands free showcase of different AIs hence you wont actually play you will simply choose your side and watch how they interact and hope your team wins!

AI features: FSM, Behaviour trees and GOAP. 

1. FSM will be implemented on basic worker ants giving them states such as seek, flee and eat. 
2. Behaviour trees will be implemented for the queen ant allowing it to have a more complex set of behaviours than the basic workers as the queen will be managing the size of the colony.
3. GOAP will be implemented for Soldier ants giving them a dynamic planning system allowing them to strategize against the enemy ants in real time hopefully causing interesting interactions.

Target game engine is unity 

Taking inspiration from real life ant colonies I aim to implement a pheromone system to alert other ants when a member of the colony finds something like a rival ant or food. The plan for this pheromone system is for ants to leave a trail of invisible detection cubes behind which other ants will be able to collide with and cause a response based on what the stimuli was.

Level design (Design inspired from league of legends: 3 main paths to force interactions)
<img width="450" height="250" alt="mapa" src="https://github.com/user-attachments/assets/1855e665-3c98-4203-86dd-6f5c07d2972e" />



Methodology - Kanban(below) : Simple plan of action is to work on the AI functionalities first getting my 3 models working then work on the other aspects such as level design and pathfinding algorithms 

TODO (sort of in order):
1. Workout sensors
2. Make Pheremone system
3. Implement more advanced behaviours for all 3 AIs 
4. Integrate everything into one game scene
5. Debug and Test

In Progress:
1. Implement basic GOAP - still need to add in base behaviour


DONE:
1. Implement basic FSM
   
<img width="250" height="80" alt="Recording 2026-11-11 151513" src="https://github.com/user-attachments/assets/1043f1e7-43fd-4c19-a823-ed33f07562b5" />
   
2. Implement basic BT
   
   <img width="250" height="80" alt="Recording 2026-11-11 151936" src="https://github.com/user-attachments/assets/136fd700-09d7-4087-8f76-0a2a80711885" />
   
3. Implement basic GOAP
   
   <img width="200" height="120" alt="ant" src="https://github.com/user-attachments/assets/4ad1d5c6-edc9-4790-ad7d-4cd38a96565a" />
4. Plan out and build the game map
<img width="450" height="250" alt="Screenshot 2026-11-25 193035" src="https://github.com/user-attachments/assets/79a76b08-ca9a-4b14-81a2-315d46642abf" />

5. Constructed A* algorithm with navmesh#
   <img width="450" height="250" alt="image" src="https://github.com/user-attachments/assets/6060811d-ea5f-46c0-979b-f2171a358b19" />



Code profiling: Monitor RAM usage especially when implementing the pheromone system

Ant model used: "Walking Ant" (https://skfb.ly/oQ8sz) by kenchoo is licensed under Creative Commons Attribution-NonCommercial (http://creativecommons.org/licenses/by-nc/4.0/).
