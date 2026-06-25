masm 
model small 
.386
.stack 400h 
.data
    sign db      ? 
    x    dw      ? 
    y    dw      ?
    f    dw      ?
    stroka0 db  'f = (4589 / 29) * X + (Y - 5625)',13,10,'$'
    stroka1 db 'Enter x:  ', '$'
    stroka2 db 'Enter y:  ', '$'
    stroka3 db 'Result:  ', '$'

.code

Input proc
    mov sign, 0                    
    mov ah, 01h                    
    int 21h
    cmp al, 2Dh       ;сравниваем значение в регистре al с "-"                
    jne coninput1     ;если значения не равны, переходим к coninput1
    mov sign, 1       ;если введенный символ был “-”, устанавливаем sign в 1             
    mov ah, 01h
    int 21h

coninput1:
    sub al, 30h                    
    mov ah, 0
    mov bx, 10
    mov cx, ax                     

FirstInput:
    mov ah, 01h                    
    int 21h
    cmp al, 0dh        ;сравниваем значение в  al с 0dh  “Enter”          
    je EndFirst        ;если значения равны, переходим к EndFirst            
    sub al, 30h                    
    cbw                ;расширяет байт в слово                     
    xchg ax, cx                    
    mul bx                         
    add cx, ax                     
    jmp FirstInput    ;безусловный переход к метке FirstInput              

EndFirst:
    cmp sign, 1        ;сравниваем значение переменной sign с 1            
    jne final1         ;если значения не равны, переходим к final1
    neg cx             ;меняет знак значения в регистре cx          
final1:
    ret               ;возврат из процедуры

Input endp

    start:
        mov ax,@data
        mov ds, ax
        mov ax,0
        mov bx,0
        mov cx,0
        xor edx, edx

        mov ah,09h
        mov  dx,offset stroka0
 int 21h
        mov ah,09h
        mov  dx,offset stroka1
 int 21h

        call Input          ;вызывает процедуру 
        mov x,cx
        mov ah,09h
        mov  dx,offset stroka2
        int 21h
        mov ax,0
        mov cx,0
        mov dx,0
        
        call Input
        mov y,cx
        mov ah,09h               ; вывод строки на экран
        mov  dx,offset stroka3
 int 21h

        mov dx,0

    mov ax, 4589  
    mov bx, 29
    div bx
    mul x
    mov bx, y
    sub bx, 5625
    add ax, bx
    mov f, ax

  
        
 xor dx, dx                   
    push -1         ;помещаем значение -1 на вершину стека             
    mov ax, f                     
    cmp ax, 0       ;сравниваем значение в ax с 0             
    jnl cont       ;если значение в ax >=0,переходим к cont       
    mov cx, ax                   
    mov ah, 02h     ;вывод символа               
    mov dl, '-'                    
    int 21h                        
    mov ax, cx                   
    neg ax         ;меняет знак значения   
    
cont:
    mov bx, 10 
cont2:
    mov dx, 0                     
    div bx         ;ах:bx,частное в ax, а остатоке dx
    push dx        ;значение в dx помещается на вершину стека              
    cmp ax, 0      ;сравниваем значение в ax с 0              
    jne cont2     ;если значения не равны, переходим к cont2   
    
NumOut:
    pop dx         ;значение из стека извлекается в dx              
    cmp dx, -1     ;сравниваем значение в dx с -1.               
    je exit       ;если значения равны, завершаем выполнение программы.                
    add dl, 30h                    
    mov ah, 02h                    
    int 21h                        
    jmp NumOut      ;безусловный переход к NumOut     
    
exit:
   mov ax,0
   mov bx,0
   mov cx,0
   mov dx,0

 mov ax, 4c00h
 int 21h
 end start