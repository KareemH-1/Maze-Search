from search_algorithms import UCS,DFS,BFS,best_first

n = 10
start = (0, 0)
goals = [(9, 9)]
walls = []#[(1, 0), (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8) , (1,9)]
costs = {(3,9):5 , (4,0): 10}

#data = UCS(start, goals, walls, costs, n)
#data = DFS(start, goals, walls, costs, n)
data = best_first(start, goals, walls, costs, n)
print("best first")
#print("ucs")
print("=" * 10)
print(f"path: {data['path']}")
print(f"goal: {data['goal_reached']}")
print(f"cost: {data['path_cost']}")
print(f"explored: {data['explored']}")
print(f"expanded number: {data['expanded']}")