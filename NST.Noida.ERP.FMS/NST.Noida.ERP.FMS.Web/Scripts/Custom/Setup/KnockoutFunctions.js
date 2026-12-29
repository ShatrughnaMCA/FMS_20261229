ko.observable.fn.subscribeArray = function (callbacks) {
    /// Takes three callbacks, and calls them whenever an item is added, deleted och moved in the array.

    var add, del, move;
    if (typeof callbacks === "function") {
        add = callbacks;
    }
    else {
        add = callbacks.added; // (item, newIndex)
        del = callbacks.deleted; // (item, oldIndex)
        move = callbacks.moved; // (item, oldIndex, newIndex)
    }

    var self = this
    if (self() != undefined) {
        var lastValue = self().slice();
        return self.subscribe(function (newValue) {
            var editScript = ko.utils.compareArrays(lastValue, newValue);
            lastValue = newValue.slice();
            ko.utils.arrayForEach(editScript, function (editItem) {
                switch (editItem.status) {
                    case 'added':
                        if (editItem.moved !== undefined) {
                            if (move) move(editItem.value, editItem.index, editITem.moved);
                        }
                        else {
                            if (add) add(editItem.value, editItem.index);
                        }
                        break;
                    case 'deleted':
                        if (editItem.moved === undefined) {
                            if (del) del(editItem.value, editItem.index);
                        }
                        break;
                }
            });
        });
    }
}

ko.observable.fn.select = function (selector) {
    /// Takes one callback, and calls it whenever an item is added to the array. It expects the callback
    /// to return a subscription, wich is disposed of when the item is removed.

    var self = this,
        value = self();
    if (value != undefined) {
        if (value.length === undefined) {
            // Not an array. Do a normal subscription, and call the selector immediately.
            var sub = self.subscribe(selector);
            selector(value);
            return sub;
        }
    }

    var childSubscriptions = ko.utils.arrayMap(value, selector),
        subscription = self.subscribeArray({
            'added': function (item, index) {
                var sub = selector(item);
                childSubscriptions.splice(index, 0, sub);
            },
            'deleted': function (item, index) {
                var sub = childSubscriptions[index];
                childSubscriptions.splice(index, 1);
                sub.dispose();
            },
            'moved': function (item, index, index2) {
                var sub = childSubscriptions[index];
                childSubscriptions.splice(index, 1);
                childSubscriptions.splice(index2, 0, sub);
            }
        }),

        originalDispose = subscription != undefined ? subscription.dispose : null;

    subscription.dispose = function () {
        ko.utils.arrayForEach(childSubscriptions, function (sub) {
            if (sub && sub.dispose) sub.dispose();
        });
        originalDispose.apply(this, arguments);
    }
//}
return subscription;
}