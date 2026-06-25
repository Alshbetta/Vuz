model small  
.386  
.stack 100h  
.data  

res db 'result: $'  
str db 'Y + 32 * X / 22', 0dh, 0ah, '$'  
inX db 'enter x: $'  
inY db 'enter y: $'  
chet db 0dh, 0ah, 'chetnoe, $'  
nech db 0dh, 0ah, 'nechetnoe, $'  
pol db 'polozhitelnoe$'  
neg db 'negative$ '  
x dw ?  
y db ?  
result dw ?  

.code  

Input proc  
xor dx, dx  
mov ah, 01h  
int 21h  
sub al, 30h  
mov ah, 0  
mov bx, 10  
mov cx, ax  

Loop: 
mov ah, 01h  
int 21h  
cmp al, 0dh  
je End  
sub al, 30h  
cbw  
xchg ax, cx  
mul bx  
add cx, ax  
jmp Loop   

End:  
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
;Y + 32 * X / 22
call Input  
mov ax,x 
shr ax,5 
mov cx,ax 
mov ax,x  
shr ax,7
sub bx,cx ; x/64+x/32 = 3x/64 что почти x/22
shl bx,5 
mov ch,0 
mov cl,y 
add bx,cx 


mov result, bx  
lea dx, res  
mov ah, 09h  
int 21h  

xor cx, cx  
mov ebx, 10  
mov ax, result  
cwde  ; Расширение до двойного слова
cmp eax, 0                                 
jnl st  ; Если eax больше или равно нулю
mov ecx, eax  
mov ah, 02h  
mov dl, '-'  
int 21h  
mov eax, ecx  
neg eax  
xor ecx, ecx  


st:  ; Начало цикла вывода числа
xor edx, edx  
div ebx  
push edx  ; Сохранение остатка от деления в стек
inc cx  
cmp eax, 0  
jne st  


out:  ; Начало вывода числа
pop edx  ; Извлечение остатка от деления из стека
add dl, 30h  
mov ah, 02h  
int 21h  
dec ecx  
cmp ecx, 0  
jne out  


mov cx, result  
mov ah, 09h  
test cx, 1  ; Проверка на четность
jnz nech  

lea dx, chet  
int 21h  
jmp Znak  

nech:  
lea dx, nech  
int 21h  

Znak:  ; Проверка на знак числа
test cx, 8000h  ; Проверка на отрицательность
jnz otr  

lea dx, pol  
int 21h  
jmp Ex2  

otr:  
lea dx, neg  
int 21h  

Ex2:  
mov ah, 4ch  
int 21

end start