model small          
.486                  
.stack 100h           
.data             

len equ 10            
mas db 7, -1, 8, 2, 4, 9, 8, 5, 17, 8        
res dw 0              
result db 'Result: $' 
filename db 'output.txt',0 
base dw ?             
handle dw ?           
buffer db 16 dup(0)   
resSize dw ?          

.code                  
forStr proc ;Преобразования числа в строку
mov ax, res       
mov bx, 10        
mov cx, 0         
mov di, si        ; DI указывает на начало буфера

preobrLoop:      ; Начало цикла преобразования
xor dx,dx         
div bx            
add dl, '0'       
push dx           
inc cx            
test ax,ax        ; Проверяет, равен ли AX нулю
jnz preobrLoop   ; Если нет, продолжает цикл преобразования

obrLoop:          ; Начало цикла обратного преобразования
pop dx               
mov [di],dl          
inc di               
loop obrLoop     

mov byte ptr [di], '$' ; Добавляет символ конца строки в буфер
ret                   
endp forStr         

start:                

mov ax, @data    
mov ds, ax       
xor ax,ax        

mov cx, len      
mov si, offset mas ; SI указывает на начало массива
mov dx, 0       
mov cx, 0            
mov bl,0             

findNeg:             
inc cx               
mov al, byte ptr [si] ; Загружает текущий элемент массива в AL
inc si               
and al, 80h          ; Проверяет, является ли число отрицательным
cmp al, 80h          
je foundNeg          ; Если AL = 80h

cmp cx, len          
je endtask         ; Если счетчик равен длине массива
jmp findNeg          ; Если нет

foundNeg:            
sumLoop:             
inc cx               
mov al, byte ptr [si] ; Загружает текущий элемент массива в AL
add dx, ax           

cmp cx, len          
je endtask         
inc si               
jmp sumLoop          
    

endtask:       
lea si, buffer   
mov res,dx       
mov ax, res      
    
call forStr   
lea di, buffer   
mov bx, 0        

length:        
cmp byte ptr [di + bx], '$' ; Сравнивает текущий символ с символом конца строки
je end_count     
inc bx           
jmp length 

end_count:           
mov resSize, bx  

mov ah, 3Ch      
xor cx,cx        
lea dx, filename 
int 21h          
mov handle, ax   

mov ah, 40h      
mov bx, handle   
lea dx, buffer   
mov cx, resSize  
int 21h          

mov ah, 3Eh      
mov bx, handle   
int 21h          

mov ah, 09h      
lea dx, result
int 21h

lea dx, buffer
int 21h

mov ax, 4c00h
int 21h

end start