model small
.stack 128 
.data   
x dw 1
y dw 2
f dw ?    
.code 
start: 
mov ax, @data
mov ds, ax  
 
 mov ax, 4589  
    mov bx, 29
    div bx
    mul x
    mov bx, y
    sub bx, 5625
    add ax, bx
    mov f, ax

;(4589 / 29) * x + (y - 5625)
 
mov  ax,4c00h
  int  21h
end  start
