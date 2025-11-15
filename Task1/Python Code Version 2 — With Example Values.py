import math


# 1) Define Points and Persons

class Point:
    def __init__(self, name, x, y):
        self.name = name
        self.x = x  # x-coordinate
        self.y = y  # y-coordinate

class Person:
    def __init__(self, name, home):
        self.name = name
        self.home = home



# 2) getDistance calculates Euclidean distance

def getDistance(a, b):
    dx = a.x - b.x
    dy = a.y - b.y
    return math.sqrt(dx*dx + dy*dy)



# 3) Select driver for one sick person

def select_driver_for_one(sick, people, club):
    best_driver = None
    best_cost = float('inf')

    for driver in people:
        if driver == sick:
            continue

        # Calculate total distance if this driver drives the sick person
        cost = getDistance(club, sick.home) + getDistance(sick.home, driver.home)

        if cost < best_cost:
            best_cost = cost
            best_driver = driver

    return best_driver, best_cost



# 4) Select drivers for two sick persons

def select_driver_for_two(A, B, people, club):
    drivers = [p for p in people if p != A and p != B]

    # Option 1: single driver
    best_single = None
    best_single_cost = float('inf')

    for d in drivers:
        costAB = getDistance(club, A.home) + getDistance(A.home, B.home) + getDistance(B.home, d.home)
        costBA = getDistance(club, B.home) + getDistance(B.home, A.home) + getDistance(A.home, d.home)
        total = min(costAB, costBA)
        if total < best_single_cost:
            best_single_cost = total
            best_single = d

    # Option 2: two drivers
    best_pair = None
    best_pair_cost = float('inf')

    for d1 in drivers:
        for d2 in drivers:
            if d1 == d2:
                continue
            total = getDistance(club, A.home) + getDistance(A.home, d1.home) + \
                    getDistance(club, B.home) + getDistance(B.home, d2.home)
            if total < best_pair_cost:
                best_pair_cost = total
                best_pair = (d1, d2)

    # Compare and return the best option
    if best_single_cost <= best_pair_cost:
        return ("single_driver", best_single, best_single_cost)
    else:
        return ("two_drivers", best_pair, best_pair_cost)



# 5) Example points and persons

H1 = Point("H1", 1, 5)
H2 = Point("H2", 4, 8)
H3 = Point("H3", 6, 3)
H4 = Point("H4", 2, 1)
H5 = Point("H5", 8, 6)
Club = Point("Club", 5, 5)

P1 = Person("Person1", H1)
P2 = Person("Person2", H2)
P3 = Person("Person3", H3)
P4 = Person("Person4", H4)
P5 = Person("Person5", H5)

people = [P1, P2, P3, P4, P5]


# 6) Run examples

driver, cost = select_driver_for_one(P1, people, Club)
print("Best driver for one sick person:", driver.name, "Distance:", round(cost,2))

result_type, drivers, cost = select_driver_for_two(P1, P3, people, Club)
if result_type == "single_driver":
    print(f"Single driver: {drivers.name}, Distance: {round(cost,2)}")
else:
    print("Two drivers:")
    for d in drivers:
        print("-", d.name)
    print("Total Distance:", round(cost,2))
