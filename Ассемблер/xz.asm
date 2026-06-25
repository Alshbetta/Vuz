.model small
.386
.stack 100h
.data
r dw ?
res db 'result: $'
str db 'Y + 32 * X / 22', 0dh, 0ah, '$'
inX db 'enter x: $'; x - un int
inY db 'enter y: $'; y - un char
chet db 0dh, 0ah, 'chetnoe, $'
nech db 0dh, 0ah, 'nechetnoe, $'
pol db 'polozhitelnoe$'
negi db 'negative$ '
x dw ?
y db ?

.code

Input proc
xor dx, dx
mov ah, 01h
int 21h; al - first symbol
sub al, 30h; al - first num
mov ah, 0; extension to word
mov bx, 10
mov cx, ax; cx - first num

Loop:
mov ah, 01h
int 21h; al - next num
cmp al, 0dh; compare al with "Enter"
je E;if (al == "Enter") => End
sub al, 30h; al - first num
cbw; extension to word
xchg ax, cx; ax - last num, cx - current num
mul bx; ax*10
add cx, ax; cx = all num
jmp Loop; continue entering num 

E:
ret
Input endp


start:

mov ax, @data
mov ds, ax

lea dx, str
mov ah, 09h
int 21h

lea dx, inX
int 21h

call Input
mov x, cx

lea dx, inY
mov ah, 09h
int 21h

call Input
mov y, cl

mov ax, x
mov bx, 32
mul bx
mov bx, 22
div bx
mov bl, y
cbw
add ax, bx

mov r, ax
lea dx, res
mov ah, 09h
int 21h

xor cx, cx
mov ebx, 10
mov ax, r
cwde
cmp eax, 0
jnl st
mov ecx, eax
mov ah, 02h
mov dl, '-'
int 21h
mov eax, ecx
neg eax
xor ecx, ecx

st:
xor edx, edx
div ebx
push edx
inc cx
cmp eax, 0
jne st

out:
pop edx
add dl, 30h
mov ah, 02h
int 21h
dec ecx
cmp ecx, 0
jne out

mov cx, r
mov ah, 09h
test cx, 1
jnz f

lea dx, chet
int 21h 
jmp Ex1

f:
lea dx, nech
int 21h

Ex1:
test cx, 8000h
jnz n

lea dx, pol
int 21h
jmp Ex2

n:
lea dx, negi
int 21h


Ex2:
mov ah, 4ch
int 21h

end start
