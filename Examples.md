Примеры команд:
1) Примерно равные количества слов
.\run.bat -i Examples/Documents/input_equal.txt -o Examples/Images/cloud_1_equal.png -w 1000 -h 800 --painter random
![Cloud 1](Examples/Images/cloud_1_equal.png)

2) Большая разница в количестве слов
.\run.bat -i Examples/Documents/input_dominant.txt -o Examples/Images/cloud_2_dominant.png -w 1200 -h 1000 --painter gradient
![Cloud 2](Examples/Images/cloud_2_dominant.png)

3) Множество скучных слов
.\run.bat -i Examples/Documents/input_boring.txt -o Examples/Images/cloud_3_boring.png -w 1000 -h 800 --painter random
![Cloud 3](Examples/Images/cloud_3_boring.png)

4) Явное указание цвета
.\run.bat -i Examples/Documents/input_equal.txt -o Examples/Images/cloud_4_red.png -w 1000 -h 800 --color Red
![Cloud 4](Examples/Images/cloud_4_red.png)

5) Расширение .docx
.\run.bat -i Examples/Documents/document.docx -o Examples/Images/cloud_5_docx.png -w 1200 -h 800 --painter gradient
![Cloud 5](Examples/Images/cloud_5_docx.png)

6) Другой шрифт
.\run.bat -i Examples/Documents/input_dominant.txt -o Examples/Images/cloud_6_font.png -w 1200 -h 800 --font "Times New Roman" --painter gradient
![Cloud 6](Examples/Images/cloud_6_font.png)

7) Текст прозой .txt
.\run.bat -i Examples/Documents/story.txt -o Examples/Images/cloud_7_prose_txt.png -w 1600 -h 1200 --painter random
![Cloud 7](Examples/Images/cloud_7_prose_txt.png)

8) Текст прозой .docx
.\run.bat -i Examples/Documents/story.docx -o Examples/Images/cloud_8_prose_docx.png -w 1600 -h 1200 --painter gradient
![Cloud 8](Examples/Images/cloud_8_prose_docx.png)
