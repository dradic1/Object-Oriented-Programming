from tkinter import *
from tkinter.filedialog import askopenfilename

class GrafLik:
    def __init__(self, boja, tocka):
        self.boja = boja
        self.tocka = tocka

    def SetColor(self, boja):
        self.boja = boja

    def GetColor(self):
        return self.tocka
    
    def Draw(self, canvas):
        pass

class Linija(GrafLik):
    def __init__(self, boja, tocka, tocka2):
        super().__init__(boja, tocka)
        self.tocka2 = tocka2

    def Draw(self, canvas):
        canvas.create_line(self.tocka[0], self.tocka[1], self.tocka2[0], self.tocka2[1], fill=self.boja)

class Pravokutnik(GrafLik):
    def __init__(self, boja, tocka, w,h):
        super().__init__(boja, tocka)
        self.w=w
        self.h=h

    def Draw(self, canvas):
        canvas.create_rectangle(self.tocka[0], self.tocka[1], self.w + self.tocka[0], self.h + self.tocka[1], outline=self.boja, fill="")

class Mnogokut(GrafLik):
    def __init__(self, boja, tocke):
        super().__init__(boja, tocke[0])
        self.tocke = tocke

    def Draw(self, canvas):
        canvas.create_polygon(self.tocke, outline=self.boja, fill="")

class Kruznica(GrafLik):
    def __init__(self, boja, tocka, radijus):
        super().__init__(boja, tocka)
        self.radijus = radijus

    def Draw(self, canvas):
        x, y = self.tocka
        canvas.create_oval(x - self.radijus, y - self.radijus, x + self.radijus, y + self.radijus, outline=self.boja)

class Trokut(Linija):
    def __init__(self, boja, tocka, tocka2, tocka3):
        super().__init__(boja, tocka, tocka2)
        self.tocka3 = tocka3

    def Draw(self, canvas):
        super().Draw(canvas)
        canvas.create_line(self.tocka2[0], self.tocka2[1], self.tocka3[0], self.tocka3[1], fill=self.boja)
        canvas.create_line(self.tocka3[0], self.tocka3[1], self.tocka[0], self.tocka[1], fill=self.boja)

class Elipsa(Kruznica):
    def __init__(self, boja, tocka, radijus_x, radijus_y):
        super().__init__(boja, tocka, radijus_x)
        self.radijus_y = radijus_y

    def Draw(self, canvas):
        x, y = self.tocka
        canvas.create_oval(x - self.radijus, y - self.radijus_y, x + self.radijus, y + self.radijus_y, outline=self.boja)


class Application(Frame):
    def __init__(self, master=None):
        super().__init__(master)
        self.master = master
        self.create_widgets()
        self.pack()

    def create_widgets(self):
        self.canvas = Canvas(self, bg="#999999", width=800, height=600)
        self.canvas.pack()

def OpenFile():
    file_path = askopenfilename(filetypes=[("Lik files", "*.lik"), ("All files", "*.*")])
    if file_path:
        with open(file_path, 'r') as file:
            for line in file:
                parts = line.split()
                shape_type = parts[0]
                if shape_type == "Circle":
                    boja = parts[1]
                    x = float(parts[2])
                    y = float(parts[3])
                    radijus = float(parts[4])
                    shape = Kruznica(boja, (x, y), radijus)
                    shape.Draw(app.canvas) 
                elif shape_type == "Line":
                    boja = parts[1]
                    x1 = float(parts[2])
                    y1 = float(parts[3])
                    x2 = float(parts[4])
                    y2 = float(parts[5])
                    shape = Linija(boja, (x1, y1),(x2,y2))
                    shape.Draw(app.canvas) 
                elif shape_type == "Triangle":
                    boja = parts[1]
                    x1 = float(parts[2])
                    y1 = float(parts[3])
                    x2 = float(parts[4])
                    y2 = float(parts[5])
                    x3 = float(parts[6])
                    y3 = float(parts[7]) 
                    shape = Trokut(boja, (x1, y1),(x2,y2),(x3,y3))
                    shape.Draw(app.canvas)
                elif shape_type == "Rectangle":
                    boja = parts[1]
                    x1 = float(parts[2])
                    y1 = float(parts[3])
                    w = float(parts[4])
                    h = float(parts[5]) 
                    shape = Pravokutnik(boja,(x1, y1),w,h)
                    shape.Draw(app.canvas)
                elif shape_type == "Ellipse":
                    boja = parts[1]
                    x = float(parts[2])
                    y = float(parts[3])
                    xos = float(parts[4])
                    yos = float(parts[5])
                    shape = Elipsa(boja, (x, y), xos, yos)
                    shape.Draw(app.canvas)
                elif shape_type == "Polygon":
                    boja = parts[1]
                    dots = []
                    for i in range(2, len(parts), 2):
                        x = float(parts[i])
                        y = float(parts[i + 1])
                        dots.append((x, y))
                    shape = Mnogokut(boja, dots)
                    shape.Draw(app.canvas)
                    
root = Tk()
root.geometry("800x600")
menu = Menu(root)

file = Menu(menu, tearoff=0)
file.add_command(label='Open', command=OpenFile)
file.add_command(label='Exit', command=quit)
menu.add_cascade(label='File', menu=file)
root.config(menu=menu)

app = Application(root)
root.mainloop()
