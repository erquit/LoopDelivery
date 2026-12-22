# Editing conversations

Open **Tools → Loop Delivery → Conversations** in Unity. Stop Play Mode to edit. You can read the script while playing.

1. Choose a speaker or search for a phrase, a place or a conversation ID. For example, search for `rosa`, then open `rosa.early`. The top of the right pane explains when it plays.
2. Click the words to change them. Choose a speaker on each line. **Add line**, **Up**, **Down**, and **Remove** change the order. Ctrl+Z undoes an edit. A star beside the title means there are unsaved changes.
3. Edit **Return line** to change what an NPC says when the same offer is reopened. The default speaker says it in place of the last line the player saw. Unread lines and the final choice still play. Change **Button wording and default speaker** to edit the speaker or the final action captions. Empty captions use the normal quest wording.
4. Open **Predict** on an individual line to edit the courier's paraphrase and the reply. “Additional lines” counts lines *after* this one. Zero covers the current line alone. The preview shows the full passage this would replace. Leave the paraphrase blank to turn Predict off, and clear the reply and skip count. Predict appears after every covered line has been heard on an earlier morning. Keep new reactions and decisions outside the covered passage.
5. Press **Check**, then **Save**. Switching conversations also saves the current asset. Play from `Main` or `TitleScreen` to see the result.

## Which text plays?

| Moment | Example to search |
| --- | --- |
| First delivery, in time | `rosa.early` |
| Player pressed Esc during that offer | **Return line** in `rosa.early` |
| Player comes back after the delivery | `rosa.safe` |
| Player arrives after the fire | `rosa.late` |
| Checking back after the fire | `rosa.after` |
| The promise on another morning | `rosa.offer`, `rosa.retry`, `rosa.roll`, `rosa.ate` |
| A later Wednesday visit | `wed.rosa`, then `wed.rosa.again` |

A change of quest state can trigger a different conversation. A second visit while waiting for an item usually has its own short reminder. Wednesday and the next Tuesday start fresh visit histories.

Use **Times, codes and Predict** to preview `{fire}`, `{up}`, `{down}`, `{cutoff}`, `{bike}`, and `{gate}`. Edit those values once on [Route.asset](../../Assets/_Game/Data/Oakhaven/Route.asset). You can use `<b>important words</b>` for emphasis. Break long speeches across several short lines.

## Where changes live

- **Locate** selects the live asset in [Story/Lines](../../Assets/_Game/Data/Oakhaven/Story/Lines/). Each conversation is a separate file. Share its `.asset` changes with the team. Changing the text needs no scene rebuild, code change or reimport.
- [Story/Cast](../../Assets/_Game/Data/Oakhaven/Story/Cast/) holds the shared names and portraits. [Story/Notes](../../Assets/_Game/Data/Oakhaven/Story/Notes/) holds the text on the right page of the Notebook. [Story.asset](../../Assets/_Game/Data/Oakhaven/Story.asset) links conversation IDs, deliveries and discoveries. Keep its IDs stable when editing prose.
- **Export TSV** writes a review copy of all current dialogue to `Tools/Oakhaven/Story.export.tsv`. Tabs and embedded newlines are escaped. The game reads the Unity assets. The original `Story.tsv` and `Returns.tsv` are one-time authoring inputs. Running the initial story importer again can overwrite changes.
- Quest actions, rewards and the conditions for each conversation live in [DeliveryGame.Interactions.cs](../../Assets/_Game/Scripts/Oakhaven/Story/DeliveryGame.Interactions.cs) and [DeliveryGame.Districts.cs](../../Assets/_Game/Scripts/Oakhaven/Story/DeliveryGame.Districts.cs). Wording alone never grants items or changes the quest.
