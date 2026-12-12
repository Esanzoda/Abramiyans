int n1 = 2;
int n2 = 2;

char c = 'n';
switch (c)
{
    case 'n':
        switch (n1)
        {
            case -1:
                c = 'e';
                break;
            case 1:
                c = 'w';
                break;
            case 2:
                c = 's';
                break;
        }

        switch (c)
        {
            case 'e':
                switch (n2)
                {
                    case -1:
                        c = 's';
                        break;
                    case 1:
                        c = 'n';
                        break;
                    case 2:
                        c = 'w';
                        break;
                }

                break;
            case 'w':
                switch (n2)
                {
                    case -1:
                        c = 'n';
                        break;
                    case 1:
                        c = 's';
                        break;
                    case 2:
                        c = 'e';
                        break;
                }

                break;
            case 's':
                switch (n2)
                {
                    case -1:
                        c = 'w';
                        break;
                    case 1:
                        c = 'e';
                        break;
                    case 2:
                        c = 'n';
                        break;
                }

                break;
        }

        break;

    // s
    case 's':
        switch (n1)
        {
            case -1:
                c = 'w';
                break;
            case 1:
                c = 'e';
                break;
            case 2:
                c = 'n';
                break;
        }

        switch (c)
        {
            case 'e':
                switch (n2)
                {
                    case -1:
                        c = 's';
                        break;
                    case 1:
                        c = 'n';
                        break;
                    case 2:
                        c = 'w';
                        break;
                }

                break;
            case 'w':
                switch (n2)
                {
                    case -1:
                        c = 'n';
                        break;
                    case 1:
                        c = 's';
                        break;
                    case 2:
                        c = 'e';
                        break;
                }

                break;
            case 'n':
                switch (n2)
                {
                    case -1:
                        c = 'e';
                        break;
                    case 1:
                        c = 'w';
                        break;
                    case 2:
                        c = 's';
                        break;
                }

                break;
        }

        break;
    //e
    case 'e':
        switch (n1)
        {
            case -1:
                c = 's';
                break;
            case 1:
                c = 'n';
                break;
            case 2:
                c = 'w';
                break;
        }

        switch (c)
        {
            case 'n':
                switch (n2)
                {
                    case -1:
                        c = 'e';
                        break;
                    case 1:
                        c = 'w';
                        break;
                    case 2:
                        c = 's';
                        break;
                }

                break;
            case 'w':
                switch (n2)
                {
                    case -1:
                        c = 'n';
                        break;
                    case 1:
                        c = 's';
                        break;
                    case 2:
                        c = 'e';
                        break;
                }

                break;
            case 's':
                switch (n2)
                {
                    case -1:
                        c = 'w';
                        break;
                    case 1:
                        c = 'e';
                        break;
                    case 2:
                        c = 'n';
                        break;
                }

                break;
        }

        break;
    //w
    case 'w':
        switch (n1)
        {
            case -1:
                c = 'n';
                break;
            case 1:
                c = 's';
                break;
            case 2:
                c = 'e';
                break;
        }

        switch (c)
        {
            case 'n':
                switch (n2)
                {
                    case -1:
                        c = 'e';
                        break;
                    case 1:
                        c = 'w';
                        break;
                    case 2:
                        c = 's';
                        break;
                }

                break;
            case 'e':
                switch (n2)
                {
                    case -1:
                        c = 's';
                        break;
                    case 1:
                        c = 'n';
                        break;
                    case 2:
                        c = 'w';
                        break;
                }

                break;
            case 's':
                switch (n2)
                {
                    case -1:
                        c = 'w';
                        break;
                    case 1:
                        c = 'e';
                        break;
                    case 2:
                        c = 'n';
                        break;
                }

                break;
        }

        break;
}

Console.WriteLine(c);