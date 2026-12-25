import pygame as pg

pg.init()
clock = pg.time.Clock()

screen_w = 500
screen_h = 500

screen = pg.display.set_mode((screen_w, screen_h))
screen.fill((0,0,0))

pg.display.set_caption("Pygame Window")
icon = pg.image.load("./icon.png")
pg.display.set_icon(icon)

running = True
tick = 0

while running:
    events = pg.event.get()
    for event in events:
        if event.type == pg.QUIT:
            running = False
            
        elif event.type == pg.KEYDOWN:
            if event.key == pg.K_ESCAPE:
                running = False
            
            elif event.key == pg.K_SPACE:
                print("Space pressed!")
            
        elif event.type == pg.KEYUP:
            if event.key == pg.K_SPACE:
                print("Space unpressed!")
    
    pg.display.flip()
    
    clock.tick(50)
    tick += 1