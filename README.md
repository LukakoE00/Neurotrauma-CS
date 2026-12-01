<p align="center">
<img width="512" height="512" alt="NTCSCover" src="https://github.com/user-attachments/assets/4779fdb7-a335-4151-9312-83225f461232" />
</p>

<h1>Neurotrauma C#</h1>

A complete re-write of Neurotrauma in C# (with a dash of Lua).
- Better performance, less stuttering and efficent memory usage.
- Brand new QOL features.
- Bug fixes.
- New additions.

Prior releases can be found under "Releases". To revert back download the zip and extract it into local mods.

<h3>Links</h3>

<hr>
C# Documentation (for Barotrauma) can be found [here](https://luatrauma.github.io/Luatrauma.Docs/api/cs/client/html/)

Lua Documentation (for Barotrauma) can be found [here](https://evilfactory.github.io/LuaCsForBarotrauma/lua-docs/)

NT C# Template Repository can be found [here](https://github.com/BigEvilGreenBean/Neurotrauma-CS-Addon-Template)

<h3>Code & Requirements</h3>

<hr>

- Namespace: _Neurotrauma_
  
- PascalCase is recommended. Following C# conventions.

- If you're going to be running this locally, change the LocalMods folder directory in **Build.props**. IDK if there is a better way to do this without GitHub constantly changing it.

- Download Visual Studio (Not Visual Code Studio!!!) with the .NET addon, then open the Neurotrauma.sln file using it to have the entire project visible and easily navigatable.

- If you want to test, you should go to the top side of the screen and under 'Build' hit 'Rebuild Solution'; this will re-generate the entire LocalMod. You can then Launch Barotrauma via Visual Studio or the normal way.

- Everything within the **_Assets_** folder gets copied into LocalMods alongside the C# code, already compiled.

<h3>Contributions/Pull Requests</h3>

<hr>

NT C# and NT in general is open source (obviously) and encourages others to report issues or fix those issues themselves. There is no strict guideline to making a pull request or reporting an issue, however please include details regarding the version of NT, what addons were in use and what the fix does. Any vibe coded pull request will not be accepted, don't waste your time making it.

<h3>Credits</h3>

<hr>

<h4>Development Team</h4>

* Lukako: Bug fixes and content additions

* Cookie:  Item / Affliction / StatTypes Register and Humanupdate loop designer

* BigEvilGreenBean: Main Asset Developer and Original Humanupdate loop designer
  
* Finka: Imported Dynamic Item system from Lua

* Walter: Helped in spirit 🙏

<h4>Original Developers</h4>

* Tina/Mannatu: For making the original NT mod in Lua.

* Heelge: For maintaing/updating the NT Fork.

<h4>Community Members</h4>

* Rosa, FancyPants, Captain Isaac, SzaraKryik, JustGlassin, Azure, Medium Tank M4A1 76, Greenie, Lillian Vorpa, daxtimex, miralay1915 for their contributions in the community and/or reporting bugs.

<h4>Localization</h4>

* English: ThousandFields

* Russian: Heelge

* Brazilian Portuguese: Pombo Espadachim

* Italian: Rosa

* Polish: Normal Person
