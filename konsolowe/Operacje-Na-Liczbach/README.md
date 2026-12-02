# Operacje na tablicach

Aplikacja konsolowa napisana w języku C#, realizująca zestaw operacji na jednowymiarowej tablicy liczb całkowitych z wykorzystaniem programowania obiektowego.

## Działanie programu
Program główny tworzy obiekt klasy `OperacjeNaTablicach` o rozmiarze większym niż 20 (domyślnie 50 elementów). Konstruktor klasy inicjalizuje prywatne pola oraz wypełnia tablicę liczbami pseudolosowymi z zakresu od 1 do 1000.

Następnie aplikacja wywołuje kolejne metody klasy:
* `WyswietlTablice` – wypisuje wszystkie elementy tablicy w formacie `<indeks>: <wartość>`.
* `WyszukajLiczbe` – wyszukuje pierwsze wystąpienie podanej liczby i zwraca jej indeks (lub `-1` w przypadku braku elementu); komunikat w konsoli wyświetlany jest wyłącznie po znalezieniu wartości.
* `WyswietlNieparzysta` – wypisuje wszystkie liczby nieparzyste z tablicy oraz zwraca ich łączną liczbę.
* `ObliczArytmetyczna` – oblicza i zwraca średnią arytmetyczną wszystkich elementów tablicy.