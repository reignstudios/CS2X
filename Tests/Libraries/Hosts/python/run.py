# A host in Python that runs a program which was written as a library and does nothing else:
# it imports the module its second argument names from the folder its first argument names,
# and ends with what CS2X_Main returned. So such a library prints what the program prints as
# an executable. The same file is the host for Python 3 and for Python 2.7.
import sys

sys.path.insert(0, sys.argv[1])
library = __import__(sys.argv[2])
sys.exit(library.CS2X_Main(sys.argv[3:]))
