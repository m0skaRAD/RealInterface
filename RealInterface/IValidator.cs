using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;

namespace RealInterface
{
    internal interface IValidator
    {
        bool Validate();
    }
    internal class PassValidator : IValidator
    {
        private string _password;
        public PassValidator(string password)
        {
            _password = password;
        }

        public bool Validate()
        {
            bool HasDigit = false;
            bool HasUpper = false;
            bool HasSpecial = false;
            for(int i = 0; i < _password.Length; i++)
            {
                if (char.IsDigit(_password[i]))
                {
                    HasDigit = true;
                }
                if (char.IsUpper(_password[i]))
                {
                    HasUpper = true;
                }
                if (_password[i] >= 32 && _password[i] <= 47 || _password[i] >= 58 && _password[i] <= 64 || _password[i] >= 91 && _password[i] <= 96 || _password[i] >= 123 && _password[i] <= 126)
                {
                    HasSpecial = true;
                }
                if (HasDigit && HasSpecial && HasUpper)
                {
                    return true;
                }
            }
            return false;
        }
    }
    internal class EmailValidator : IValidator
    {
        private string _email;

        public EmailValidator(string email)
        {
            _email = email;
        }
        public bool Validate()
        {
            bool endsGood = false;
            if (_email.EndsWith("@gmail.com") || _email.EndsWith("@yahoo.com") || _email.EndsWith("@ukr.net"))
            {
                endsGood = true;
            }
            if (_email.StartsWith('@'))
            {
                return false;
            }
            if (!endsGood)
            {
                return false;
            }
            int dogamount = 0;
            for (int i = 0; i < _email.Length; i++) {
                if (_email[i] < 32 || _email[i] > 126)
                {
                    return false;
                }
                if (_email[i] >= 32 && _email[i] <= 45 || _email[i] == 47 || _email[i] >= 58 && _email[i] <= 63 || _email[i] >= 91 && _email[i] <= 96 || _email[i] >= 123 && _email[i] <= 126)
                {
                    return false;
                }
                if (_email[i] == 64)
                {
                    dogamount++;
                }
            }
            if (dogamount > 1)
            {
                return false;
            }
            return true;
        }
    }
}
