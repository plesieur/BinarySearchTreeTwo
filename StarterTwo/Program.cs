using System;
using System.Text;

namespace Binary_Search_Tree
{
    class Node
    {
        private int _data;
        private Node _left;
        private Node _right;

        public Node(int value)
        {
            _data = value;
            _left = null;
            _right = null;
        }

        public int Data
        {
            get { return _data; }
            set { _data = value; }
        }

        public Node Left
        {
            get { return _left; }
            set { _left = value; }
        }

        public Node Right
        {
            get { return _right; }
            set { _right = value; }
        }
    }


    class BinarySearchTree
    {
        private Node _root;
        private int _count;

        public BinarySearchTree()
        {
            _root = null;
            _count = 0;
        }

        public void addLeaf(int value)
        {

            if (_count == 0)
            {
                Node current = new Node(value);
                _root = current;
            }
            else
            {
                insertLeaf(_root, value);
            }
            _count++;
        }

        private void insertLeaf(Node current, int value)
        {

            if (value < current.Data)
            {
                if (current.Left == null)
                {
                    current.Left = new Node(value);
                }
                else
                {
                    insertLeaf(current.Left, value);
                }
            }
            if (value > current.Data)
            {
                if (current.Right == null)
                {
                    current.Right = new Node(value);
                }
                else
                {
                    insertLeaf(current.Right, value);
                }
            }
        }

        public void printTreeOrder()
        {
            if (_count == 0)
            {
                Console.WriteLine("Empty Tree");
            }
            else
            {
                printLeaf(_root);
            }
        }

        private void printLeaf(Node current)
        {
            if (current.Left != null)
            {
                printLeaf(current.Left);
            }

            Console.WriteLine(current.Data);

            if (current.Right != null)
            {
                printLeaf(current.Right);
            }
        }


        public void printTreeLevel()
        {

            int level;
            Node current;
            int depth;
            string[] treeLevel = new string[100];

            if (_root == null)
            {
                Console.WriteLine("Empty Tree");
            }
            else
            {
                level = 1;
                current = _root;
                depth = printLevel(current, level, -1, treeLevel);
                Console.WriteLine("Depth: {0}  Count: {1}", depth, _count);
                for (int i = 0; i <= depth; i++)
                {
                    Console.WriteLine(treeLevel[i]);
                }
            }
        }

        private int printLevel(Node current, int level, int parent, string[] treeLevel)
        {
            int tempR = level;
            int tempL = level;
            int rv = level;

            treeLevel[level] = String.Concat(treeLevel[level], current.Data, " [" + parent +
                "], ");
            if (current.Left != null)
            {
                tempL = printLevel(current.Left, level + 1, current.Data, treeLevel);
            }
            if (current.Right != null)
            {
                tempR = printLevel(current.Right, level + 1, current.Data, treeLevel);
            }
            if (tempL > rv)
                rv = tempL;
            if (tempR > rv)
                rv = tempR;

            return rv;


        }

        public bool doesExist(int value)
        {
            if (_root == null) return false;

            return (doesValueExist(_root, value));
        }

        private bool doesValueExist(Node current, int value)
        {
            bool rv = false;

            if (current.Data == value)
            {
                rv = true;
            }
            else if ((value < current.Data) && (current.Left != null))
            {
                rv = doesValueExist(current.Left, value);
            }
            else if ((value > current.Data) && (current.Right != null))
            {
                rv = doesValueExist(current.Right, value);
            }

            return rv;
        }

        public void deleteNode(int value)
        {
            Node current;
            Node parent;
            bool leftNode;

            if (_root == null) return;

            current = _root;
            parent = null;
            leftNode = true;
            while (true)
            {
                if (current.Data == value)
                {
                    if ((current.Left == null) && (current.Right == null))
                    {
                        if (parent == null)
                        {
                            _root = null;
                        }
                        else if (leftNode)
                        {
                            parent.Left = null;
                        }
                        else
                        {
                            parent.Right = null;
                        }
                        _count--;
                    }
                    else if ((current.Left != null) && (current.Right != null))
                    {
                        int temp = minimum(current.Right);
                        deleteNode(temp);
                        current.Data = temp;
                    }
                    else
                    {
                        if (parent == null)
                        {
                            if (current.Left != null)
                            {
                                _root = current.Left;
                            }
                            else
                            {
                                _root = current.Right;
                            }
                        }
                        else if (current.Left != null)
                        {
                            if (leftNode)
                            {
                                parent.Left = current.Left;
                            }
                            else
                            {
                                parent.Right = current.Left;
                            }
                        }
                        else
                        {
                            if (leftNode)
                            {
                                parent.Left = current.Right;
                            }
                            else
                            {
                                parent.Right = current.Right;
                            }
                        }
                        _count--;
                    }
                    break;
                }
                else if (value < current.Data)
                {
                    parent = current;
                    current = current.Left;
                    leftNode = true;
                }
                else
                {
                    parent = current;
                    current = current.Right;
                    leftNode = false;
                }
            }
        }

        int minimum(Node current)
        {
            if (current.Left == null)
            {
                return current.Data;
            }
            else
            {
                return minimum(current.Left);
            }

        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            BinarySearchTree tree = new BinarySearchTree();
            int intTemp = 0;

            while (true)
            {

                if (getInput("Input next data element (-1 to exit): ", ref intTemp))
                {
                    if (intTemp < 0) break;
                    tree.addLeaf(intTemp);
                    Console.WriteLine("Tree in Order");
                    tree.printTreeOrder();
                } 
            }

            Console.WriteLine("Tree by Level");
            tree.printTreeLevel();

            while (true)
            {
                if (getInput("Input data element to search for (-1 to exit): ", ref intTemp))
                {
                    if (intTemp < 0) break;
                    Console.WriteLine("{0} found? {1}", intTemp, tree.doesExist(intTemp));
                }
            }

            while (true)
            {
                if (getInput("Input data element to delete (-1 to exit): ", ref intTemp))
                {

                    if (intTemp < 0) break;
                    if (tree.doesExist(intTemp))
                    {
                        tree.deleteNode(intTemp);
                        Console.WriteLine("  Deleted Node '{0}' from tree", intTemp);
                    }
                    else
                    {
                        Console.WriteLine("  Node '{0}' does not exist", intTemp);
                    }
                    Console.WriteLine("Tree in Order");
                    tree.printTreeOrder();
                    Console.WriteLine("Tree by Level");
                    tree.printTreeLevel();
                }

            }

            Console.WriteLine("Hit 'Enter' to exit");
            Console.ReadLine();
        }

        static bool getInput(string prompt, ref int value)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out value))
            {
                return true;
            }
            else
            {
                Console.WriteLine("Error: Invalid input. Please enter a valid integer!");
                return false;
            }
        }
    }
}
