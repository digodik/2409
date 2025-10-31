using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ04
{
    public class TimeInterval
    {
        protected int startHours;
        protected int startMinutes;

        protected int endHours;
        protected int endMinutes;

        public TimeInterval(int startHours, int startMinutes, int endHours, int endMinutes)
        {
            if (startHours >= 0 && startHours <= 24)
            {
                this.startHours = startHours;
            }
            else
            {
                throw new ArgumentException("Невірний аргумент startHours.");
            }

            if (startMinutes >= 0 && startMinutes <= 60)
            {
                this.startMinutes = startMinutes;
            }
            else
            {
                throw new ArgumentException("Невірний аргумент startMinutes.");
            }

            if (endHours >= 0 && endHours <= 24)
            {
                this.endHours = endHours;
            }
            else
            {
                throw new ArgumentException("Невірний аргумент endHours.");
            }

            if (endMinutes >= 0 && endMinutes <= 60)
            {
                this.endMinutes = endMinutes;
            }
            else
            {
                throw new ArgumentException("Невірний аргумент endMinutes.");
            }

            if (startHours > endHours)
            {
                throw new ArgumentException("Пачаткова година не може бути більше за кінцеву");
            }
        }

        public TimeInterval(string period)
        {
            if (string.IsNullOrWhiteSpace(period) || period == null)
            {
                throw new ArgumentException("Невірний формат рядка.");
            }
            string[] parts = period.Split('-');

            if (parts.Length != 2)
            {
                throw new ArgumentException("Невірний формат рядка.");
            }

            string[] partsBegin = parts[0].Split(":");

            if (partsBegin.Length != 2)
            {
                throw new ArgumentException("Невірний формат рядка.");
            }

            string[] partsEnd = parts[1].Split(":");

            if (partsEnd.Length != 2)
            {
                throw new ArgumentException("Невірний формат рядка.");
            }

            int hoursBegin = int.Parse(partsBegin[0]);
            int minutesBegin = int.Parse(partsBegin[1]);

            int hoursEnd = int.Parse(partsEnd[0]);
            int minutesEnd = int.Parse(partsEnd[1]);

            this.startHours = hoursBegin;
            this.startMinutes = minutesBegin;

            this.endHours = hoursEnd;
            this.endMinutes = minutesEnd;
        }

        public override string ToString()
        {
            return $"{this.startHours:d2}:{this.startMinutes:d2}-{this.endHours:d2}:{this.endMinutes:d2}";
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is TimeInterval)) return false;
            var other = obj as TimeInterval;
            if (other == null) return false;

            return this.startHours == other.startHours && this.startMinutes == other.startMinutes
                && this.endHours == other.endHours && this.endMinutes == other.endMinutes;
        }

        public static bool operator ==(TimeInterval t1, TimeInterval t2) => t1.Equals(t2);
        public static bool operator !=(TimeInterval t1, TimeInterval t2) => !t1.Equals(t2);

        public override int GetHashCode()
        {
            //return 1;
            return HashCode.Combine(startHours, startMinutes, endHours, endMinutes);
        }

        //public static TimeInterval operator +(TimeInterval a, int b)
        //{

        //    return new TimeInterval(a.startHours, a.startMinutes + b, a.endHours, a.endMinutes + b);

        //}

        public static TimeInterval operator +(TimeInterval a, int b)
        {
            int startTotal = a.startHours * 60 + a.startMinutes + b;
            int endTotal = a.endHours * 60 + a.endMinutes + b;

            if (startTotal < 0 || endTotal > 24 * 60)
            {
                throw new ArgumentOutOfRangeException("Результат виходить за межі доби (00:00–24:00).");
            }

            int newStartHours = startTotal / 60;
            int newStartMinutes = startTotal % 60;
            int newEndHours = endTotal / 60;
            int newEndMinutes = endTotal % 60;

            return new TimeInterval(newStartHours, newStartMinutes, newEndHours, newEndMinutes);
        }

        public static TimeInterval operator -(TimeInterval a, int b)
        {
            int startTotal = a.startHours * 60 + a.startMinutes - b;
            int endTotal = a.endHours * 60 + a.endMinutes - b;

            if (startTotal < 0 || endTotal > 24 * 60)
            {
                throw new ArgumentOutOfRangeException("Результат виходить за межі доби (00:00–24:00).");

            }

            int newStartHours = startTotal / 60;
            int newStartMinutes = startTotal % 60;
            int newEndHours = endTotal / 60;
            int newEndMinutes = endTotal % 60;

            return new TimeInterval(newStartHours, newStartMinutes, newEndHours, newEndMinutes);
        }

        public int Length()
        {
            int startTotal = startHours * 60 + startMinutes;
            int endTotal = endHours * 60 + endMinutes;
            return endTotal - startTotal;
        }

        public bool Overlaps(TimeInterval other)
        {
            int startA = this.startHours * 60 + this.startMinutes;
            int endA = this.endHours * 60 + this.endMinutes;
            int startB = other.startHours * 60 + other.startMinutes;
            int endB = other.endHours * 60 + other.endMinutes;

            return startA < endB && startB < endA;
        }

        public bool Overlaps(int minute)
        {
            int start = startHours * 60 + startMinutes;
            int end = endHours * 60 + endMinutes;
            return minute >= start && minute <= end;
        }

        public string this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return $"{startHours:d2}:{startMinutes:d2}";
                    case 1:
                        return $"{endHours:d2}:{endMinutes:d2}";
                    default:
                        throw new IndexOutOfRangeException("Допустимі індекси: 0 (start), 1 (end).");
                }
            }
        }

        public string this[string name]
        {
            get
            {
                if (name.Equals("start", StringComparison.OrdinalIgnoreCase))
                {
                    return $"{startHours:d2}:{startMinutes:d2}";
                }
                else if (name.Equals("end", StringComparison.OrdinalIgnoreCase))
                {
                    return $"{endHours:d2}:{endMinutes:d2}";
                }
                else
                {
                    throw new ArgumentException("Допустимі значення: \"start\" або \"end\" (без врахування регістру).");
                }
            }
        }

        public static explicit operator int(TimeInterval t)
        {
            return t.Length();
        }



    }
}
