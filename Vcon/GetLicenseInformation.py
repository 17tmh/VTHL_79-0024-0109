#!/usr/bin/python3

import subprocess
import argparse
import platform

def GetCopyrightFile(packageName):
    fileList = subprocess.run(['dpkg', '-L', packageName], stdout=subprocess.PIPE).stdout.decode('utf-8')
    copyrightFileCounter = 0
    copyrightFile = None
    for file in fileList.split("\n"):
        if file.endswith(packageName.split(":")[0] + "/copyright"):
            copyrightFile = file.strip()
            copyrightFileCounter += 1
    assert(copyrightFileCounter <= 1), f"{packageName}: Found more than one copyright file!"
    return copyrightFile

def GetPackages(dpkgQuery):
    """
    A line with a package in the dpkgQuery looks like:
    ii  x11-utils  7.7+5  amd64  X11  utilities
    """
    packageList = []
    for line in dpkgQuery.split("\n"):
        partsInLine = line.split()
        if len(partsInLine) > 0 and partsInLine[0] == "ii":
            packageName = partsInLine[1]
            packageVersion = partsInLine[2]
            packageList.append((packageName, packageVersion))
    return packageList

def GetPackageInfo(packageName, packageVersion):
    packageInfo = f"## {packageName}\n"
    packageInfo += f"- Package version: `{packageVersion}`\n"
    file = GetCopyrightFile(packageName)
    if file is None:
        packageInfo += "- No license information file found!\n"
    else:
        packageInfo += f"- License information under: `{file}`\n"
        f = open(file, "r")
        packageInfo += f"```\n{f.read()}```\n"
        f.close()
    return packageInfo

if __name__ == '__main__':
    if platform.system() != "Linux":
        print("This script is for Linux only!")
        exit()
    
    try:
        subprocess.run(['dpkg-query', '--help'], stdout=subprocess.DEVNULL).check_returncode()
    except:
        print("Cannot execute dpkg-query. Probably your Linux is no Debian derivative.")
        exit()

    outfile = "PackageLicenseInformation.md"

    parser = argparse.ArgumentParser()
    parser.add_argument('-f', '--file', action='store_true', help = f"store output in file {outfile}")
    args = parser.parse_args()

    packageQuery = subprocess.run(['dpkg-query', '-l'], stdout=subprocess.PIPE).stdout.decode('utf-8')

    if args.file is True:
        outfile = open(outfile, "w")
    
    for packageName, packageVersion in GetPackages(packageQuery):
        packageInfo = GetPackageInfo(packageName, packageVersion)
        if args.file is True:
            outfile.write(packageInfo)
        else:
            print(packageInfo, end="")

    if args.file is True:
        outfile.close()
