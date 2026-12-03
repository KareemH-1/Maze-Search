from read_algo_inp import readData
from output import writeOutput
from time_taken import start_timer, time_taken

'''
def test_readData():
    start_time = start_timer()
    data = readData()
    name = data.get("name")
    
    time = time_taken(start_time)
    output = f"Python received {name}. Algorithm completed in {time}"
    data = {"output": output}
    writeOutput(data)
'''


'''
function GRAPH-SEARCH (problem)

frontier <- { NODE (problem. INITIAL)
reached <- { problem. INITIAL }
while frontier is not empty do
    node <- POP (frontier)
    if problem. IS-GOAL (node. STATE) then return node
    for each child in EXPAND (problem, node) do
        if child.STATE is not in reached then
            add child. STATE to reached
            add child to frontier
return failure
'''

'''
def a_star(start, goals, neighbors, cost, h):
...
    return {
        "explored": ["A", "C", "B", "E", "D", "F"], # red animation order
        "path": ["A", "B", "D", "F"], # green path
        "goal_reached": "F",
        "path_cost": 10,
        "expanded": 6
    }
'''


# start (x,y)
# goals [(x,y), ....]
# walls [(x,y), ....]
# costs {(x,y): cost, ....}
# n: the size of the grid
def run_algorithm():
    start_time = start_timer()
    data = readData()
    algorithm = data.get("algorithm")
    
    start = data.get("start")
    goals = data.get("goals")
    walls = data.get("walls")
    costs = data.get("costs")
    n = data.get("n")
    
    if (start is None):
        writeOutput({"error": "start must be provided"})
        return
    elif (goals is None):
        writeOutput({"error": "goals must be provided"})
        return
    elif (n is None):
        writeOutput({"error": "n must be provided"})
        return
    
    if algorithm == "UCS":
        data = UCS(start, goals, walls, costs, n)
    elif algorithm == "DFS":
        data = DFS(start, goals, walls, costs, n)
    elif algorithm == "BFS":
        data = BFS(start, goals, walls, costs, n)    
    else:
        writeOutput({"error": f"the algorithm {algorithm} isnt done"})
        return

    time = time_taken(start_time)
    data["time"] = time
    writeOutput(data)

def DFS(start, goals, walls, costs,n):
    dir = 4
    stack = [start]
    visited=[start]
    parent = {}
    path_cost = 0
    parent[start]=None
    while len(stack) > 0:
        current_node = stack[len(stack)-1]
        if(current_node in goals):
            path=[]
            goal=current_node
            while parent[current_node] != None:
                path.append(current_node)
                current_node=parent[current_node]
            if current_node not in path:
                path.append(current_node)
                
            path.reverse()
            return{
                "goal_reached": goal,
                "path": path,
                "path_cost": path_cost,
                "explored": visited,
                "expanded": len(visited)
            }
                     
        for i in range(dir):
            if i == 0:
                new_loc = (current_node[0],current_node[1] + 1)
            if i == 1:
                new_loc = (current_node[0]+1,current_node[1])
            if i == 2:
                new_loc = (current_node[0],current_node[1]-1)
            if i == 3:
                new_loc = (current_node[0]-1,current_node[1])

            if(new_loc[0] < 0 or new_loc[0] >= n or new_loc[1] < 0 or new_loc[1] >= n):
                continue
            if new_loc in walls:
                continue
            
            if new_loc not in visited:
                stack.append(new_loc)
                if new_loc in costs:
                    path_cost += costs[new_loc]
                else:
                    path_cost += 1
                    
                visited.append(new_loc)
                parent[new_loc]=current_node
                break     
        else:
            stack.pop()

    path_cost = 0
    for location in visited:
        path_cost += costs.get(location, 1)

    return{
                "goal_reached": None,
                "path": [],
                "path_cost": path_cost,
                "explored": visited,
                "expanded": len(visited)
            }

'''function DFS(start, goals)  
stack ← [start]; 
visited ← {start}; 
parent[start] ← ∅

if start is a goal then return start
while stack is not empty do
u ← TOP(stack) // look, do not remove
if u has an unvisited child v then // left → right
PUSH(v); add v to visited; parent[v] ← u
if v is a goal then return path to v
else
POP(stack) // backtrack
return failure
'''


def UCS(start, goals, walls, costs , n):

    frontier = [(0, start)]
    visited = [(start, 0 , None)] # (node, cost, parent)
    
    while len(frontier) > 0:
        frontier.sort(key=lambda x: x[0]) 
        popped = frontier.pop(0)
        pop_cost, pop_node = popped
        
        if pop_node in goals:
            path = []
            current_node = pop_node
            while current_node is not None:
                path.append(current_node)
                for v in visited:
                    if v[0] == current_node:
                        current_node = v[2]
                        break
                    
            path.reverse()
            return {
                "explored": [r[0] for r in visited],
                "path": path,
                "goal_reached": pop_node,
                "path_cost": pop_cost,
                "expanded": len(visited)
            }
        
           
        directions = [(0, 1), (1, 0), (0, -1), (-1, 0)]
        for direction in directions:
            if (pop_node[0] + direction[0] >= 0 and pop_node[0] + direction[0] < n and
                pop_node[1] + direction[1] >= 0 and pop_node[1] + direction[1] < n):
                neighbor = (pop_node[0] + direction[0], pop_node[1] + direction[1])
            
                if neighbor not in walls:    
                
                    new_cost = pop_cost
                    if (neighbor in costs):
                        new_cost += costs[neighbor]
                    else:
                        new_cost += 1
                        
                    if neighbor not in [v[0] for v in visited]:
                        frontier.append((new_cost, neighbor))
                        visited.append((neighbor, new_cost, pop_node))
                    else:
                        for i in range(len(visited)):
                            if visited[i][0] == neighbor and new_cost < visited[i][1]:
                                visited[i] = (neighbor, new_cost, pop_node)
                                break
            
            
    path_cost = 0
    for node_data in visited:
        path_cost += costs.get(node_data[0], 1)

    return {
        "explored": [r[0] for r in visited],
        "path": [],
        "goal_reached": None,
        "path_cost": path_cost,
        "expanded": len(visited)
    }


def BFS(start, goals, walls, costs , n):

    frontier = [start]
    visited = [(start, 0, None)]

    explored = []

    while len(frontier) > 0:

        pop_node = frontier.pop(0)

        explored.append(pop_node)

        if pop_node in goals:

            path = []
            current_node = pop_node

            while current_node is not None:
                path.append(current_node)

                for v in visited:
                    if v[0] == current_node:
                        current_node = v[2]
                        break

            path.reverse()

            for v in visited:
                if v[0] == pop_node:
                    pop_cost = v[1]
                    break

            return {
                "explored": explored,
                "path": path,
                "goal_reached": pop_node,
                "path_cost": pop_cost,
                "expanded": len(explored)
            }
        
        directions = [(0, 1), (1, 0), (0, -1), (-1, 0)]
        for direction in directions:
           if (pop_node[0] + direction[0] >= 0 and
                pop_node[0] + direction[0] < n and
                pop_node[1] + direction[1] >= 0 and
                pop_node[1] + direction[1] < n):

                neighbor = (
                    pop_node[0] + direction[0],
                    pop_node[1] + direction[1]
                )

                if neighbor not in walls:

                    if neighbor not in [v[0] for v in visited]:

                        for v in visited:
                            if v[0] == pop_node:
                                new_cost = v[1]
                                break

                        if neighbor in costs:
                            new_cost += costs[neighbor]
                        else:
                            new_cost += 1

                        frontier.append(neighbor)

                        visited.append((neighbor, new_cost, pop_node))

    path_cost = 0
    for location in explored:
        path_cost += costs.get(location, 1)

    return {
        "explored": explored,
        "path": [],
        "goal_reached": None,
        "path_cost": path_cost,
        "expanded": len(explored)
    }


if __name__ == "__main__":
    run_algorithm()
