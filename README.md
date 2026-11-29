------------------Central Networking Architecture------------------
Using netcode, and unitys multiplayer play mode. 
Client Server network topology.
All synchronised objects are set to distributable ownership (this was a mistake I made due to not understanding the meaning of ownership at the time, in my topology it should have been none).
Destructible cubes are set to owner authority, tanks and their separately controlled cannons are also owner authority. 
Missiles and explosions are server authority. 

-------------------------POST-MORTEM-------------------------
I basically started this course with absolutely no prior knowledge of network programming so I am not surprised at how flawed my final creation is. Not only does the tanks have owner authority making hacking trivial even on a Client Server server network topology, but the server basically has zero validation or confirmation code built in. This is primarily due to me being unfamiliar with how exactly unity handles this, and where to put the “server-side” code. I now know that NetCode uses one script for both the server and the client, and then you simply use IsServer and IsClient and IsOwner to separate behavior along with RPC calls. If I were to improve upon my solution, that is a mindset I would go in with immediately from the start. I started this project as a singleplayer game to then turn into a networking game as I had never worked with networking in video games before. One major problem too is that the animations for the explosions aren’t on the client side, and is an event synchronised between all clients, while it should only have its position calculated on the server, and its animation played on the client. 
Furthermore, I have included a video of me hacking the client by changing values in the editor, which shows the problem of having owner authority in competitive games. My opponent did not like fighting against a tank with 50 000 hp and 600% movement speed. 
All systems built for this project are my own, except for the already present NetCode package code and Unity game engine code of course. 
All in all, it has been very educational, and a perfect course to partake in before the networked games semester project. 
