class Player{
    constructor(health,strength, xp, gold,xpReward,goldReward,currentWeapon,goldMultiplication,xpMultiplication){
        this.health = 100
        this.strength = 20
        this.xp = 0
        this.gold = 50
        this.currentWeapon = currentWeapon || 0
        this.goldMultiplication = 1.0
        this.xpMultiplication = 1.0
        this.inventory = []
    }
    //combat methods
    attackMonster(monster){
        let damage = this.strength
        if(Math.random()<= .4){
            monster.health -= damage
            this.defeatedMonster(monster)
        }
        else{
            console.log("Your attack missed")
            monster.monsterAttack(this)
        }
            
    }
    attackBoss(boss){
        let damage = this.strength
        if(Math.random()<= .4){
            boss.health -= damage
            this.defeatedBoss(boss)
        }
        else{
            console.log("Your attack missed")
            boss.bossAttack(this)
        }
    }
    evadeMonster(monster){
        if(Math.random()<= 1){
            console.log("You evaded a monster attack")
        }else{
            monster.monsterAttack(this)
        }
    }
    evadeBoss(boss){
        if(Math.random() <= 1){
            console.log("You evaded a boss's attack")
        }else{
            boss.bossAttack(this)
        }
    }
    run(){
        this.goTown()
    }
    //mechanism methods
    //to finish when location class class done as i plan to just change location
    // similar to location[0] just gonna do that so location class does everything
    goTown(){}
    goShop(){}
    goUpgradeShop(){}
    goLabyrinth(){}
    goFightBoss(){}
    goBackToLabyrinth(){}
    goBackToFightBoss(){}
    //to finish today 22/08/2024
    //do the win method later :)
    winGame(){}
    lose(){
        if(this.health <= 0){
            console.log("You lose the game!")
            this.restart()
        }
    }
    restart(){
        this.health = 100
        this.strength = 20
        this.gold = 50
        this.xp = 0
        this.goTown()
    }
    reset(){
        this.restart()
    }
    //shop mechanism methods
    buyHealth(){
        let healthExtra = 30
        if(this.gold >=30){
            this.health += healthExtra
            console.log(healthExtra + "health added to health bar")
        }else{
            console.log("Not enough gold")
        }
    }
    buyStrength(){
        let strengthExtra = 30
        if(this.gold >=30){
            this.strength += strengthExtra
            console.log(strengthExtra + "strength added to health bar")
        }else{
            console.log("Not enough gold")
        }
    }
    //upgrade weapon requires a weapon class which isnt implemented yet
    buyWeapon(weapon){
        if(this.gold >= 30){
            this.gold -= 30
            weapon.upgradeWeapon1(this)
        }else{
            console.log("not enough gold")
        }
    }
    multiplyGold(goldMultiplication){
        if(goldMultiplication == 1.0){
            this.goldMultiplication += 0.5
        }else if(goldMultiplication >=5.0){
            console.log("You have hit the maximum.")
        }
    }
    multiplyXp(xpMultiplication){
        if(xpMultiplication == 1.0){
            this.xpMultiplication += 0.5
        }else if(xpMultiplication >=5.0){
            console.log("You have hit the maximum.")
        }
    }
}
class Monster{
    constructor(name,health,strength, xp, gold){
        this.health = health
        this.strength = strength
        this.xp = xp
        this.gold = gold
        this.monsters = [
                {
                    name: "Vortex Serpant",
                    health: 120,
                    strength: 30
                },
                {
                    name: "Ironclad Behemoth ",
                    health: 180,
                    strength:60
                },
                {
                    name: "Shadowfiend",
                    health: 220,
                    strength: 120
                }
            ];
    }
    //combat methods
    //finish today 22/08/2024
    monsterAttack(player){
        let monsterDamage = this.strength;
        if(Math.random()<= .5){
            console.log(`You have taken ${monsterDamage} damage`)
            player.health -= monsterDamage
        }else{
            player.evadeMonster(this);
        }
    }
    monsterEvade(player){
        if(Math.random()<= .4){
            console.log("Monster evaded the attack!")   
        }else{
            console.log("The attack successfully hit the target!")
            player.monsterAttack(this)
        }
    }
    //mechanism methods
    //finish today 22/08/2024
    defeatedMonster(player){
        if(this.health <= 0){
            player.goTown()
            console.log("You defeated a monster")
        }
    }
    fightVortexSerpant(location){
      fightingMonster = 0;
      console.log("Monster Name: "+ Monster[fightingMonster].name)
      console.log("Monster Health: "+ Monster[fightingMonster].health)
      location.Locations[5]
    }
    fightIroncladBehemoth(location){
      fightingMonster = 1;
      console.log("Monster Name: "+ Monster[fightingMonster].name)
      console.log("Monster Health: "+ Monster[fightingMonster].health)
      location.Locations[5]
    }
    fightShadowfiend(location){
      fightingMonster = 2;
      console.log("Monster Name: "+ Monster[fightingMonster].name)
      console.log("Monster Health: "+ Monster[fightingMonster].health)
      location.Locations[5]
    }
    fightStormBreaker(location){
      fightingBoss = 0
      console.log("Boss Name: "+ Bosses[fightingBoss].name)
      console.log("Boss Health: "+ Bosses[fightingBoss].health)
      location.Locations[6]
    }
}
class Bosses{
    constructor(name,health,strength, xp, gold){
        this.health = health
        this.strength = strength
        this.xp = xp
        this.gold = gold
        this.bosses = [
                {
                    name: "Stormbreaker Colosus",
                    health: 420,
                    strength: 200
                },
                {
                    name: "Fire Dragon",
                    health: 480,
                    strength: 240
                },
                {
                    name: "Void Reaver",
                    health: 550,
                    strength: 300
                }
            ];
    }
    //combat methods
    //finish today 22/08/2024
    bossAttack(player){
        let bossDamage = this.strength;
        if(Math.random()<= .5){
            console.log(`You have taken ${bossDamage} damage`)
            player.health -= bossDamage
        }else{
            player.evadeBoss(this);
        }
    }
    bossEvade(player){
        if(Math.random()<= .4){
            console.log("Boss monster evaded the attack!")   
        }else{
            console.log("The attack successfully hit the target!")
            player.bossAttack(this)
        }
    }
    //mechanism methods
    //finish today 22/08/2024
    defeatedBoss(player){
        if(this.health <= 0){
            player.goTown()
            console.log("You defeated a boss monster")
        }
    }
    fightDragon(location){
      fightingBoss = 1
      console.log("Boss Name: "+ Bosses[fightingBoss].name)
      console.log("Boss Health: "+ Bosses[fightingBoss].health)
      location.Locations[6]
    }
    fightVoidReaver(location){
      fightingBoss = 2
      console.log("Boss Name: "+ Bosses[fightingBoss].name)
      console.log("Boss Health: "+ Bosses[fightingBoss].health)
      location.Locations[6]
    }
}
class weapons{
    constructor(name,power,effect){
        this.name = name
        this.power = power
        this.effect = effect
        this.weaponsList = [
                {
                    name: "Blade of vitality",
                    power: 25,
                    effect: 0.15  //health
                },
                {
                    name: "Hammer of Titans",
                    power: 40,
                    effect: 20  //strength
                },
                {
                    name: "Sword of the Phoenix",
                    power: 35,
                    effect: 0.10 //health
                },
                {
                    name: "Axe of the Berserker",
                    power: 50,
                    effect: 25 //strength
                },
                {
                    name: "Shadow dagger",
                    power: 20,
                    effect: 0.10 //strength
                },
                {
                    name: "Guardians shield",
                    power: 15,
                    effect: 25 //health
                }
            ];
            upgradeWeapon1(player);{
                let weaponAdd = this.weaponsList[player.currentWeapon]
                if(currentWeapon != null){
                    player.inventory.push(weaponAdd)
                    console.log("In your inventory new weapon was added: "+ weaponAdd.name)
                    addEffect(player)
                }else{
                    console.log("Invalid weapon selection")
                }
            }
            addEffect(player);{
                switch(player.currentWeapon){
                    case 0:
                        player.health += (player.health * 0.15)
                        break;
                    case 1:
                        player.health -= (player.health * 0.15)
                        player.strength += 20
                        break;
                    case 2: 
                        player.strength -= 20
                        player.health += (player.health * 0.10)
                        break;
                    case 3:
                        player.health -= (player.health * 0.10)
                        player.strength += 25
                        break;
                    case 4:
                        player.strength -= 25
                        player.strength += player.strength * 0.10
                        break;
                    case 5:
                        player.strength -= player.strength * 0.10
                        player.health += 25
                        break;
                    default:
                        console.log("There are only 6 weapons. Index doesnt exist")
                        break;
                }
                
            }
    }
}
class Locations{
    constructor(player, monster,weapons, boss){
        this.player = player
        this.monster = monster
        this.weapons = weapons;
        this.boss = boss
        this.location = [
                {
                    name: "Town",
                    "button-text": ["Go to Shop","Go to Labyrinth","Go fight a Boss", "Reset"],
                    "button-functions": [
                        ()=>this.goShop(),
                        ()=>this.goLabyrinth(),
                        ()=>this.goFightBoss(),
                        ()=>this.player.reset()
                        ],
                    text: "You are in town."
                },
                {
                    name: "Shop",
                    "button-text": ["Gold multiplier","Xp multiplier","Go to Upgrade Shop","Go to town"],
                    "button-functions": [
                            ()=>this.goldMultiplication(),
                            ()=>this.xpMultiplication(),
                            ()=>this.goUpgradeShop(),
                            ()=>this.goTown()
                        ],
                    text: "You are at shop."
                },
                {
                    name: "Upgrade Shop",
                    "button-text": ["Buy health","Buy strength","Upgrade weapon","Go back to shop"],
                    "button-functions": [
                            ()=>this.buyHealth(),
                            ()=>this.buyStrength(),
                            ()=>this.buyWeapon(weapons),
                            ()=>this.goShop()
                        ],
                    text: "You are in upgrade shop"
                },
                {
                    name: "Labyrinth",
                    "button-text": ["Vortex Serpent","Ironclad Behemoth","Shadowfiend","Go to Town"],
                    "button-functions": [
                            ()=>this.fightVortexSerpant(),
                            ()=>this.fightIroncladBehemoth,
                            ()=>this.fightShadowfiend(),
                            ()=>this.goTown
                        ],
                    text: "You are in Labyrinth."
                },
                {
                    name: "Fight Boss",
                    "button-text": ["Stormbreaker Colossus","Fire Dragon","Void Reaver","Go to Town"],
                    "button-functions": [
                            ()=>this.fightStormBreaker(),
                            ()=>this.fightDragon,
                            ()=>this.fightVoidReaver(),
                            ()=>this.goTown
                        ],
                    text: "You are in fight boss arena, pick the boss u want to fight."
                },
                {
                    name: "Monster Fight",
                    "button-text": ["Attack","Evade","Run","Go back"],
                    "button-functions": [
                    ()=>this.attackMonster(),
                    ()=>this.evadeMonster(),
                    ()=>this.run(),
                    ()=>this.goBackToLabyrinth()
                    ],
                    text: "You are fighting a monster"
                },
                {
                    name: "Boss Fight",
                    "button-text": ["Attack","Evade","Run","Go Back"],
                    "button-functions": [
                        ()=>this.attackBoss(),
                        ()=>this.evadeBoss(),
                        ()=>this.run(),
                        ()=>this.goBackToFightBoss()
                        ],
                    text: "You are fighting a boss"
                },
                {
                    name: "Lose",
                    "button-text": ["Try again","Try again","Try again","Try again"],
                    "button-functions": [
                        ()=>this.restart(),
                        ()=>this.restart(),
                        ()=>this.restart(),
                        ()=>this.restart()
                        ],
                    text: "You Lost the game"
                },
                {
                    name: "Win",
                    "button-text": [],
                    "button-functions": [],
                    text: " some text"
                }
            ];
        
    }
}
const player = new Player();
const locations = new Locations(
    player, // Assuming you have a player instance
    [
        // Array of Monster instances
        new Monster("Vortex Serpent", 120, 30, 100, 50),
        new Monster("Ironclad Behemoth", 180, 60, 150, 75),
        new Monster("Shadowfiend", 220, 120, 200, 100)
    ],
    [
        // Array of Weapon instances
        new Weapon("Blade of Vitality", 25, 0.15),
        new Weapon("Hammer of Titans", 40, 20),
        new Weapon("Sword of the Phoenix", 35, 0.10),
        new Weapon("Axe of the Berserker", 50, 25),
        new Weapon("Shadow Dagger", 20, 0.10),
        new Weapon("Guardians Shield", 15, 25)
    ],
    [
        // Array of Boss instances
        new Boss("Stormbreaker Colossus", 420, 200, 300, 150),
        new Boss("Fire Dragon", 480, 240, 400, 200),
        new Boss("Void Reaver", 550, 300, 500, 250)
    ]
);