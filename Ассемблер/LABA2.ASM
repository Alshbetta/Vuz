.model small
.386
.data
.stack 1000h  
x dw 1
y dw 2
z dw 3
f dD ?
.code

start:        ;4589 + (29 + x - y) + z - 562235
mov ax,@data
mov ds,ax
mov ax, 4589
add ax, 29
add ax, x
sub ax, y
add ax, z
mov dx,0
mov bx,943bh
mov cx, 8h
sub ax, bx
sbb dx, cx
mov WORD PTR [F], AX
MOV WORD PTR [F+2], dX
inc ax
adc dx, 0

exit: 
mov ax,4c00h
int 21h  
end start
