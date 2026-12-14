using System;

namespace PublicPortfolio.Samples
{
    // C_Class 숫자 야구 실습의 판정 로직을 공개용으로 재작성했습니다.
    public static class NumberBaseball
    {
        public static (int strikes, int balls) Compare(string answer, string guess)
        {
            Validate(answer, nameof(answer));
            Validate(guess, nameof(guess));

            int strikes = 0;
            int balls = 0;

            for (int i = 0; i < answer.Length; i++)
            {
                if (answer[i] == guess[i])
                    strikes++;
                else if (answer.IndexOf(guess[i]) >= 0)
                    balls++;
            }

            return (strikes, balls);
        }

        private static void Validate(string value, string parameterName)
        {
            if (value == null || value.Length != 3)
                throw new ArgumentException("Enter exactly three digits.", parameterName);

            int used = 0;
            foreach (char c in value)
            {
                if (c < '0' || c > '9')
                    throw new ArgumentException("Use digits from 0 to 9.", parameterName);

                int bit = 1 << (c - '0');
                if ((used & bit) != 0)
                    throw new ArgumentException("Digits must be distinct.", parameterName);

                used |= bit;
            }
        }
    }
}
