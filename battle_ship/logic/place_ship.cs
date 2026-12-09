using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace battle_ship.logic
{
    public class place_ship
    {
        /// <summary>
        /// Проверяет поля вокруг корабля
        /// </summary>
        /// <param name="startRow">Стартовый столбик</param>
        /// <param name="startColumn">Стартовая строка</param>
        /// <param name="length">Длина корабля</param>
        /// <param name="isHorizontal">Горизонтально или вертикально</param>
        /// <param name="playerGrid">Передаваемый размер сетки</param>
        /// <returns>Возвращает true false</returns>
        public bool CanPlaceShip(int startRow, int startColumn, int length, int[,] playerGrid, int SizeGrid, bool isHorizontal)
        {
            if (startRow < 0 || startColumn < 0 || startRow >= SizeGrid || startColumn >= SizeGrid)
            {
                return false;
            }

            if (isHorizontal && startColumn + length > SizeGrid)
            {
                return false;
            }
            if (!isHorizontal && startRow + length > SizeGrid)
            {
                return false;
            }

            // Проверка полей вокруг
            int rMin = Math.Max(0, startRow - 1);
            int rMax = Math.Min(SizeGrid - 1, isHorizontal ? startRow + 1 : startRow + length);
            int cMin = Math.Max(0, startColumn - 1);
            int cMax = Math.Min(SizeGrid - 1, isHorizontal ? startColumn + length : startColumn + 1);

            for (int r = rMin; r <= rMax; r++)
            {
                for (int c = cMin; c <= cMax; c++)
                {
                    if (playerGrid[r, c] != 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }


        /// <summary>
        /// Постановка корабля
        /// </summary>
        /// <param name="startRow">Стартовый столбик</param>
        /// <param name="startColumn">Стартовая строка</param>
        /// <param name="length">Длина корабля</param>
        /// <param name="isHorizontal">Горизонтально или вертикально</param>
        /// <param name="playerGrid">Передаваемый размер сетки</param>
        public void PlaceShip(int startRow, int startColumn, int length, int[,] playerGrid, bool isHorizontal)
        {
            for (int i = 0; i < length; i++)
            {
                if (isHorizontal)
                {
                    playerGrid[startRow, startColumn + i] = 1;
                }
                else
                {
                    playerGrid[startRow + i, startColumn] = 1;
                }
            }
        }

        /// <summary>
        /// Обнуляет значения при новом переносе корабля
        /// </summary>
        /// <param name="startRow">Стартовый столбик</param>
        /// <param name="startColumn">Стартовая строка</param>
        /// <param name="length">Длина корабля</param>
        /// <param name="isHorizontal">Горизонтально или вертикально</param>
        /// <param name="playerGrid">Размер сетки</param>
        public void RemoveShip(int startRow, int startColumn, int length, int[,] playerGrid, bool isHorizontal)
        {
            for (int i = 0; i < length; i++)
            {
                if (isHorizontal)
                {
                    playerGrid[startRow, startColumn + i] = 0;
                }
                else
                {
                    playerGrid[startRow + i, startColumn] = 0;
                }
            }
        }
    }
}
